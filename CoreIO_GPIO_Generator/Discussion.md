# Discussion Paper
## YAML-Based SoC and Board Definition Framework for nanoFramework

### Version 1.0

---

# Executive Summary

This paper proposes a YAML-based hardware description system for nanoFramework boards and SoCs. The objective is to create a maintainable, self-documenting, and code-generation-friendly mechanism for describing GPIO capabilities, board functions, peripheral mappings, and hardware metadata.

The generated output provides strongly typed GPIO definitions that automatically expose valid operations through IntelliSense while preventing unsupported operations at compile time.

For example:

```csharp
var led = Soc.GPIO22.AsOutput();

var button = Soc.GPIO0.AsInput();

var interrupt = Soc.GPIO1.AsInterrupt();
```

If GPIO1 does not support digital output, the following code cannot compile:

```csharp
Soc.GPIO1.AsOutput();
```

This eliminates the need for runtime GPIO capability checking and significantly improves developer experience.

---

# Design Goals

The YAML schema is designed to:

- Provide a single source of truth for SoC and board definitions.
- Support source generation.
- Generate self-documenting APIs.
- Support multiple boards based on the same SoC.
- Capture both GPIO capabilities and peripheral routing information.
- Support future expansion without breaking compatibility.
- Enable IntelliSense-driven GPIO selection.

---

# High Level Structure

A board definition consists of three primary sections:

```yaml
schemaVersion: 1

soc:
  ...

board:
  ...

pins:
  - ...
```

The file represents a single board and its associated SoC.

---

# SoC Definition

The `soc` section describes the processor family and package.

Example:

```yaml
soc:
  family: ESP32-P4
  device: ESP32-P4
  package: AQFN68
```

| Property | Description |
|-----------|-------------|
| family | Processor family |
| device | Specific device |
| package | Physical package variant |

---

# Board Definition

The `board` section contains board-level metadata.

Example:

```yaml
board:
  name: Makerverse ESP32-P4
  manufacturer: Core Electronics
  revision: "1.0"
```

| Property | Description |
|-----------|-------------|
| name | Board name |
| manufacturer | Board manufacturer |
| revision | Hardware revision |

---

# Pin Definition

Pins are defined in the `pins` collection.

Example:

```yaml
pins:

  - name: GPIO22
    number: 22
    description: Status LED
    accessible: true
```

## Pin Properties

| Property | Description |
|-----------|-------------|
| name | Pin identifier |
| number | Native GPIO number |
| description | Human-readable description |
| accessible | Indicates user accessibility |
| connector | Physical connector mapping |
| capabilities | GPIO capabilities |
| peripheralCapabilities | Alternate peripheral mappings |
| boardFunctions | Board-level functions |
| adc | ADC information |
| dac | DAC information |
| pwm | PWM information |
| touch | Touch information |
| uart | UART mappings |
| reserved | Reserved pin information |
| notes | Additional documentation |

---

# Connector Mapping

Connector information maps GPIO pins to physical board connectors.

Example:

```yaml
connector:
  name: J1
  pin: 8
```

Meaning:

- GPIO is available on connector J1.
- Physical position is pin 8.

---

# GPIO Capabilities

Capabilities define which APIs become available in generated code.

Example:

```yaml
capabilities:
  - DigitalInput
  - DigitalOutput
  - Interrupt
```

Generated API:

```csharp
Soc.GPIO22.AsInput();

Soc.GPIO22.AsOutput();

Soc.GPIO22.AsInterrupt();
```

---

# Supported Capabilities

The following capability names are currently proposed:

```yaml
DigitalInput
DigitalOutput
Interrupt
Adc
Dac
Pwm
Touch
Uart
I2C
Spi
I2S
Can
Usb
PullUp
PullDown
OpenDrain
Rtc
Wakeup
```

These capabilities are primarily used by code generation and documentation.

---

# Board Functions

Board functions describe how a GPIO is used by the board itself.

Example:

```yaml
boardFunctions:
  - subsystem: LED
    signal: STATUS_LED
```

Another example:

```yaml
boardFunctions:
  - subsystem: Display
    signal: Backlight
```

These entries are informational and help developers understand board-level wiring.

---

# Peripheral Capabilities

Peripheral capabilities describe alternate functions provided by the SoC.

Example:

```yaml
peripheralCapabilities:
  - peripheral: UART0
    signal: TX
    interface: Console
```

Another example:

```yaml
peripheralCapabilities:
  - peripheral: SPI2
    signal: MOSI
```

This information can be used by future generators to create peripheral-specific APIs.

---

# ADC Definition

Example:

```yaml
adc:
  - unit: ADC1
    channel: 0
```

Complete GPIO example:

```yaml
- name: GPIO2
  number: 2

  capabilities:
    - DigitalInput
    - Adc

  adc:
    - unit: ADC1
      channel: 0
```

---

# DAC Definition

Example:

```yaml
dac:
  - channel: 0
```

Complete example:

```yaml
- name: GPIO4
  number: 4

  capabilities:
    - Dac

  dac:
    - channel: 0
```

---

# PWM Definition

Example:

```yaml
pwm:
  - unit: MCPWM0
    operator: 0
    signal: A
```

Complete example:

```yaml
- name: GPIO3
  number: 3

  capabilities:
    - Pwm

  pwm:
    - unit: MCPWM0
      operator: 0
      signal: A
```

---

# UART Definition

Example:

```yaml
uart:
  - unit: UART0
    signal: TX
```

Complete example:

```yaml
- name: GPIO20
  number: 20

  capabilities:
    - Uart

  uart:
    - unit: UART0
      signal: TX
```

---

# Touch Definition

Example:

```yaml
touch:
  - channel: 0
```

Complete example:

```yaml
- name: GPIO5
  number: 5

  capabilities:
    - Touch

  touch:
    - channel: 0
```

---

# Reserved Pins

Pins may be reserved by onboard hardware and unavailable for user applications.

Example:

```yaml
reserved:
  owner: USB
  reason: Native USB D+
  preventUsage: true
```

Example usage:

```yaml
- name: GPIO46
  number: 46

  accessible: false

  reserved:
    owner: USB
    reason: Native USB D+
    preventUsage: true
```

---

# Notes

Additional documentation may be provided using the notes section.

Example:

```yaml
notes:
  - Boot strap pin
  - Avoid external pull-down during reset
```

---

# Example Board Definition

```yaml
schemaVersion: 1

soc:
  family: ESP32-P4
  device: ESP32-P4
  package: AQFN68

board:
  name: Makerverse ESP32-P4
  manufacturer: Core Electronics
  revision: "1.0"

pins:

  - name: GPIO0
    number: 0
    description: User button

    accessible: true

    connector:
      name: J1
      pin: 1

    capabilities:
      - DigitalInput
      - Interrupt
      - PullUp

    boardFunctions:
      - subsystem: Buttons
        signal: USER_BUTTON

  - name: GPIO22
    number: 22
    description: Status LED

    accessible: true

    connector:
      name: J1
      pin: 2

    capabilities:
      - DigitalInput
      - DigitalOutput
      - Interrupt
      - OpenDrain

    boardFunctions:
      - subsystem: LED
        signal: STATUS_LED

  - name: GPIO2
    number: 2
    description: Analog input

    accessible: true

    capabilities:
      - DigitalInput
      - Adc

    adc:
      - unit: ADC1
        channel: 0

  - name: GPIO20
    number: 20
    description: UART0 TX

    accessible: true

    capabilities:
      - DigitalInput
      - DigitalOutput
      - Uart

    uart:
      - unit: UART0
        signal: TX

    peripheralCapabilities:
      - peripheral: UART0
        signal: TX
        interface: Console
```

---

# Generated API Model

The generator creates strongly typed GPIO objects.

Example:

```csharp
public static class Soc
{
    public static readonly GPIO0 GPIO0 = new();
    public static readonly GPIO22 GPIO22 = new();
}
```

Generated GPIO type:

```csharp
public sealed class GPIO22 :
    IDigitalInputPin,
    IDigitalOutputPin,
    IInterruptPin
{
    public int PinNumber => 22;
}
```

---

# Resulting Developer Experience

Valid operations appear automatically:

```csharp
var led = Soc.GPIO22.AsOutput();

var input = Soc.GPIO22.AsInput();

var irq = Soc.GPIO22.AsInterrupt();
```

For GPIO0:

```csharp
var button = Soc.GPIO0.AsInput();

var interrupt = Soc.GPIO0.AsInterrupt();
```

Unsupported operations do not appear in IntelliSense:

```csharp
Soc.GPIO0.AsOutput();
```

This results in a cleaner API, fewer runtime checks, and stronger compile-time validation.

---

# Future Enhancements

Potential extensions include:

- SPI pin generation
- I²C pin generation
- UART role-specific generation (TX/RX/CTS/RTS)
- Peripheral-aware code generation
- Board package diagrams
- Pinout documentation generation
- Roslyn analyzers for peripheral routing validation
- Automatic board documentation generation from YAML

---

# Conclusion

The YAML-based board description system provides a flexible and extensible foundation for describing SoCs and development boards within nanoFramework.

By generating strongly typed GPIO definitions and exposing only valid operations through interfaces and extension methods, the framework improves discoverability, reduces runtime errors, and allows board definitions to remain entirely data-driven while preserving excellent developer ergonomics.