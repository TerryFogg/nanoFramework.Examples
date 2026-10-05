# nanoFramewrok GPIO YAML Schema Specification

Version: 1

---

# Overview

This schema provides a structured way to describe:

- MCU GPIO capabilities
- Board-specific GPIO usage
- Connector mappings
- Pin reservations
- Documentation metadata

The schema is intended for code generation of:

- GpioPin enums
- PinCapabilities masks
- XML IntelliSense documentation
- Connector lookup tables
- Validation helpers
- Board documentation

---

# Design Goals

The schema intentionally separates three different concerns.

| Concern | Purpose |
|----------|----------|
| MCU Capabilities | What the silicon can do |
| Board Functions | What the PCB currently uses the pin for |
| Connector Mapping | How users access the pin |

Example:

```yaml
capabilities:
  - DigitalInput
  - DigitalOutput
  - Interrupt
  - Usb

boardFunctions:
  - subsystem: USB1
    signal: DM
```

This means:

```text
The MCU supports:
    GPIO
    Interrupt
    USB

The board currently uses:
    USB1_DM
```

Board wiring must not change MCU capabilities.

---

# Root Document

```yaml
schemaVersion: 1

soc: ESP32-P4

board:
  name: ESP32-P4-TestBoard
  manufacturer: Terry
  revision: A

pins:
```

---

# Board Definition

```yaml
board:
  name: ESP32-P4-TestBoard
  manufacturer: Terry
  revision: A
```

| Field | Description |
|---------|---------|
| name | Board name |
| manufacturer | Board manufacturer |
| revision | Hardware revision |

---

# Pin Definition

A single GPIO definition.

```yaml
- name: GPIO21
  number: 21
```

| Field | Required | Description |
|---------|---------|---------|
| name | Yes | GPIO symbol |
| number | Yes | GPIO number |
| description | No | Documentation |
| notes | No | Informational notes |
| connector | No | Physical connector mapping |
| accessible | No | User accessible |
| capabilities | No | MCU capabilities |
| peripheralCapabilities | No | Peripheral routing information |
| boardFunctions | No | PCB usage |
| adc | No | ADC information |
| dac | No | DAC information |
| touch | No | Touch information |
| reserved | No | Reservation information |

---

# Description

```yaml
description: General purpose user GPIO
```

Appears in generated XML documentation.

---

# Notes

```yaml
notes:
  - Available on expansion connector
  - Recommended for user peripherals
```

Pure documentation.

---

# Connector

```yaml
connector:
  name: J8
  pin: 15
```

Example:

```yaml
connector:
  name: J8
  pin: 15
```

Generated into connector lookup tables.

---

# Accessible

```yaml
accessible: true
```

Indicates that the pin is intended for application use.

Examples:

```yaml
accessible: true
accessible: false
```

---

# MCU Capabilities

These generate the runtime capability mask.

```yaml
capabilities:
  - DigitalInput
  - DigitalOutput
  - Interrupt
  - Adc
  - Pwm
```

Only entries in this section affect PinCapabilities.

---

## GPIO

```yaml
DigitalInput
DigitalOutput
Interrupt
```

---

## Analog

```yaml
Adc
Dac
```

---

## Timing

```yaml
Pwm
```

---

## Communications

```yaml
I2C
Spi
I2S
Uart
Can
Usb
```

---

## Touch

```yaml
Touch
```

---

## Sleep / RTC

```yaml
Rtc
Wakeup
```

---

## Electrical Characteristics

```yaml
PullUp
PullDown
OpenDrain
```

---

# Peripheral Capabilities

Provides routing information.

```yaml
peripheralCapabilities:

  - peripheral: ADC1
    signal: CH3

  - peripheral: SPI2
    signal: MOSI

  - peripheral: UART0
    signal: TX
```

These entries:

- do not affect capability masks
- generate documentation
- describe routing options

---

# Board Functions

Describes how the PCB currently uses the pin.

```yaml
boardFunctions:
  - subsystem: USB1
    signal: DM
```

Examples:

```yaml
boardFunctions:
  - subsystem: LCD
    signal: Backlight
```

```yaml
boardFunctions:
  - subsystem: TouchController
    signal: Interrupt
```

Board functions do not modify capability masks.

---

# ADC

```yaml
adc:
  - unit: ADC1
    channel: 3

  - unit: ADC2
    channel: 7
```

Documentation only.

---

# DAC

```yaml
dac:
  - channel: 0

  - channel: 1
```

---

# Touch

```yaml
touch:
  - channel: 2

  - channel: 5
```

---

# Reserved Pins

Used for pins that should not be used by applications.

```yaml
reserved:
  owner: WiFi
  reason: Internal WiFi interface
  preventUsage: true
```

Example:

```yaml
reserved:
  owner: SDMMC
  reason: SD card interface
  preventUsage: true
```

Generates:

```csharp
PinCapabilities.Reserved
```

and documentation.

---

# Complete Board Example

```yaml
schemaVersion: 1

soc: ESP32-P4

board:
  name: ESP32-P4-TestBoard
  manufacturer: Terry
  revision: A

pins:

  - name: GPIO21
    number: 21

    description: General purpose user GPIO

    connector:
      name: J8
      pin: 15

    accessible: true

    capabilities:
      - DigitalInput
      - DigitalOutput
      - Interrupt
      - Adc
      - Pwm
      - I2C
      - Spi

    adc:
      - unit: ADC1
        channel: 3

    peripheralCapabilities:
      - peripheral: ADC1
        signal: CH3

      - peripheral: SPI2
        signal: MOSI

      - peripheral: I2C0
        signal: SDA

    notes:
      - Available on expansion connector
      - Recommended for user peripherals

  - name: GPIO24
    number: 24

    description: USB and JTAG capable IO

    capabilities:
      - DigitalInput
      - DigitalOutput
      - Interrupt
      - Usb

    peripheralCapabilities:
      - peripheral: USB1
        signal: DM

      - peripheral: JTAG
        signal: TMS

    boardFunctions:
      - subsystem: USB
        signal: USB1_DM

      - subsystem: JTAG
        signal: TMS

  - name: GPIO26
    number: 26

    description: LCD backlight control

    capabilities:
      - DigitalInput
      - DigitalOutput
      - Interrupt
      - Pwm

    peripheralCapabilities:
      - peripheral: PWM0
        signal: A

    boardFunctions:
      - subsystem: LCD
        signal: Backlight

  - name: GPIO23
    number: 23

    description: Touch controller reset

    capabilities:
      - DigitalInput
      - DigitalOutput
      - Interrupt

    boardFunctions:
      - subsystem: TouchController
        signal: Reset

  - name: GPIO7
    number: 7

    description: Internal I2C SDA

    capabilities:
      - DigitalInput
      - DigitalOutput
      - Interrupt
      - I2C

    peripheralCapabilities:
      - peripheral: I2C0
        signal: SDA

    boardFunctions:
      - subsystem: InternalI2C
        signal: SDA

  - name: GPIO8
    number: 8

    description: Internal I2C SCL

    capabilities:
      - DigitalInput
      - DigitalOutput
      - Interrupt
      - I2C

    peripheralCapabilities:
      - peripheral: I2C0
        signal: SCL

    boardFunctions:
      - subsystem: InternalI2C
        signal: SCL

  - name: GPIO14
    number: 14

    description: Reserved by onboard WiFi subsystem

    capabilities:
      - DigitalInput
      - DigitalOutput
      - Interrupt

    reserved:
      owner: WiFi
      reason: Internal WiFi interface
      preventUsage: true

  - name: GPIO39
    number: 39

    description: Reserved SDMMC interface

    capabilities:
      - DigitalInput
      - DigitalOutput
      - Interrupt

    reserved:
      owner: SDMMC
      reason: SD card interface
      preventUsage: true

  - name: GPIO0
    number: 0

    description: RTC crystal input

    capabilities:
      - Rtc

    reserved:
      owner: Clock
      reason: 32.768KHz crystal
      preventUsage: true

  - name: GPIO1
    number: 1

    description: RTC crystal output

    capabilities:
      - Rtc

    reserved:
      owner: Clock
      reason: 32.768KHz crystal
      preventUsage: true
```

---

# Generation Rules

## Capability Mask Generation

The following fields affect the generated pin mask:

```yaml
capabilities
```

```yaml
reserved
```

```yaml
pullup
```

```yaml
pulldown
```

```yaml
opendrain
```

```yaml
rtc
```

```yaml
wakeup
```

---

## Documentation-Only Fields

The following fields do not affect masks:

```yaml
description
notes
connector
accessible
peripheralCapabilities
boardFunctions
adc
dac
touch
```

These fields are used to generate:

- XML documentation
- board documentation
- connector tables
- development tooling

---

# Recommended Workflow

1. Define MCU capabilities.
2. Add peripheral routing information.
3. Add connector mappings.
4. Add board functions.
5. Add reservation information.

This guarantees that generated capability masks represent **what the MCU can do**, while board metadata describes **how the board currently uses each pin**.