# CurrencyConverter
A reusable WPF `CurrencyConverter` custom control implemented as a .NET 10 WPF class library, with currency-provider integration, unit tests, and a sample application.

The project was developed incrementally through four exercises covering custom-control authoring, currency conversion, WPF data binding/layout, and styling/templates.

## Features
- Custom WPF `CurrencyConverter` control derived from `Control`.
- Dependency properties for:
-   `SourceCurrency`
-   `TargetCurrency`
-   `SourceValue`
-   read-only `TargetValue`
- Property-change event for the public currency/value properties.
- XML documentation for the public API.
- Currency conversion through a configurable conversion provider.
- Supported-currency list exposed by the conversion provider.
- CurrencyLayer-backed exchange-rate provider.
- Cached exchange-rate data to avoid requesting the API for every conversion.
- Country-to-currency mapping stored as a project resource.
- Automatic recalculation of `TargetValue` when the source currency, target currency, or source value changes.
- Public conversion API that can use the built-in provider or a custom provider.
- WPF template-based UI with:
  - source amount editor;
  - source-currency selector;
  - read-only converted value;
  - target-currency selector.
- Currency flags displayed in the currency drop-down items while keeping the selected value text-only.
- Responsive layout using WPF Grid sizing and alignment.
- Modernized visual appearance with borders, rounded corners, spacing, and standard WPF control properties.
- Custom styles for individual control parts.
- Customizable `Background`, `Foreground`, and font properties through the control template.
- Sample WPF application demonstrating the control and its integration with a `DataGrid`.
- Product prices in the sample application update according to the selected target currency, including the target-currency column header.
- Unit tests for the public control API using NUnit and NSubstitute.

## Solution Structure

The solution is organized around three main projects:

```text
CurrencyConverter
├── CurrencyConverter/             # WPF custom control library
├── CurrencyConverter.UnitTests/   # Unit tests for the public API
└── CurrencyConverterSampleApp/    # WPF sample application
```

### CurrencyConverter

Contains the reusable control and its supporting infrastructure.

The control follows the WPF custom-control model rather than `UserControl`. Its behavior and public API live in C#, while its visual structure and appearance are defined by the WPF theme/template.

The control template is responsible for the presentation:

```text
CurrencyConverter
└── ControlTemplate
    ├── Source value TextBox
    ├── Source currency ComboBox
    ├── Target value TextBlock
    └── Target currency ComboBox
```

The currency ComboBoxes use item templates for the drop-down presentation. Currency flags are resolved from the currency code and displayed only in the open drop-down.

### CurrencyConverter.UnitTests

Contains unit tests for the public API of the control.

The tests use a substitute currency conversion provider rather than making real CurrencyLayer requests. This keeps the tests deterministic and avoids consuming the provider's API request allowance.

### CurrencyConverterSampleApp

A WPF application used to demonstrate and manually exercise the control.

It contains:

- the `CurrencyConverter` control;
- a product `DataGrid`;
- sample product data;
- dynamically calculated target-currency prices;
- a target-currency column header that follows the selected `TargetCurrency`.

## Public Control API

### `SourceCurrency`

Gets or sets the currency code used as the source currency.

Default:

```text
USD
```

### `TargetCurrency`

Gets or sets the currency code to which the source value is converted.

Default:

```text
EUR
```

### `SourceValue`

Gets or sets the monetary value to convert.

Default:

```text
1.00
```

### `TargetValue`

Read-only property containing the calculated conversion result.

The value is recalculated when any of the following changes:

- `SourceCurrency`
- `TargetCurrency`
- `SourceValue`

### Supported currencies

The control exposes the currencies supported by the configured conversion provider. The list is based on the country-to-currency mapping resource supplied for the exercise.

### Conversion provider

The control can use the built-in currency conversion provider or a custom provider. The provider abstraction keeps the control testable and allows the conversion implementation to be replaced without changing the control itself.

## Currency Conversion

The conversion provider integrates with the CurrencyLayer API.

Exchange-rate data is stored/cached rather than requesting a new rate for every conversion. This is important because the exercise specifically accounts for API usage limits and does not require real-time exchange rates.

The country-to-currency mapping is included as a project resource and is also used to determine the supported currency list.

Unit tests do not call the live CurrencyLayer API. Instead, the provider is substituted with a custom test implementation.

## WPF Styling and Templating

The control separates behavior from presentation using WPF styles and control templates.

The default template uses `TemplateBinding` for standard control properties such as:

- `Background`
- `Foreground`
- `FontFamily`
- `FontSize`
- `FontStyle`
- `FontWeight`
- `Padding`
- `BorderBrush`
- `BorderThickness`

The control also provides styles for its individual visual parts, allowing consumers to customize the appearance of the source value, source currency selector, target value, and target currency selector.

The currency selector template intentionally separates the closed and open states:

```text
Closed selector:
┌─────────────────┐
│ USD          ▼  │
└─────────────────┘

Open selector:
┌─────────────────┐
│ 🇺🇸  USD         │
│ 🇦🇱  ALL         │
│ 🇬🇧  GBP         │
│ 🇯🇵  JPY         │
└─────────────────┘
```

The selected value does not display a flag, while the drop-down items do.

## Sample Application

The sample application demonstrates both the control and its data-binding behavior.

The main window contains:

1. the `CurrencyConverter` at the top;
2. a `DataGrid` occupying the remaining available space.

The grid contains:

| Column | Description |
| --- | --- |
| Product | Sample product name |
| Price in USD | Original product price |
| Price in target currency | Price converted using the selected target currency |

Changing `TargetCurrency` updates both the converted product prices and the corresponding column header.

This provides a practical demonstration of the control's dependency-property and data-binding behavior.

## Testing

The unit-test project uses:

- [NUnit](https://www.nuget.org/packages/NUnit/)
- [NSubstitute](https://www.nuget.org/packages/NSubstitute/)

Tests cover the public behavior of the `CurrencyConverter`, including:

- default property values;
- property-change events;
- supported currencies;
- custom conversion-provider usage;
- currency conversion;
- `TargetValue` calculation;
- recalculation when source currency, target currency, or source value changes.

Live CurrencyLayer API calls are intentionally excluded from unit tests.

## Requirements

- .NET 10 SDK
- Windows
- WPF

A CurrencyLayer API access key is required when using the live currency provider.

## Build

Clone the repository and build the solution:

```bash
dotnet restore
dotnet build
```

## Run the Tests

```bash
dotnet test
```

## Run the Sample Application

Open the solution in Visual Studio and run:

```text
CurrencyConverterSampleApp
```

The sample application provides the easiest way to interact with the control and verify its data-binding, conversion, layout, and styling behavior.

## Usage

A minimal XAML usage example is:

```xml
<Window
    ...
    xmlns:local="clr-namespace:CurrencyConverter;assembly=CurrencyConverter">

    <local:CurrencyConverter
        SourceCurrency="USD"
        TargetCurrency="EUR"
        SourceValue="100" />

</Window>
```

The control can also be styled through normal WPF styling and templating mechanisms.

## Design Overview

The implementation keeps the main responsibilities separated:

```text
┌──────────────────────────────┐
│      CurrencyConverter       │
│                              │
│ Public API / State / DP      │
└──────────────┬───────────────┘
               │
               ├───────────────┐
               │               │
               ▼               ▼
┌─────────────────────┐  ┌──────────────────────┐
│ Conversion Provider │  │ WPF Theme / Template │
│                     │  │                      │
│ Rates + currencies  │  │ Layout + appearance  │
└─────────────────────┘  └──────────────────────┘
               │
               ▼
       CurrencyLayer API
```

This separation keeps conversion behavior independent from the visual implementation and makes the control easier to test and customize.

## Exercise Coverage

The completed project covers the four training stages:

### Exercise 1 — Custom Control

- Created the .NET 10 WPF control library.
- Implemented `CurrencyConverter` as a `Control`.
- Added dependency properties and change events.
- Added XML documentation.
- Added the unit-test project.
- Added the WPF sample application.

### Exercise 2 — Currency Conversion

- Added the country-to-currency mapping resource.
- Implemented the CurrencyLayer conversion provider.
- Added supported-currency discovery.
- Added provider customization for the control.
- Implemented conversion and `TargetValue` recalculation.
- Added provider-independent unit tests.

### Exercise 3 — Basic WPF View

- Implemented the control's visual layout in XAML.
- Added data binding between the template and control properties.
- Added source and target currency selectors.
- Added the read-only target value display.
- Added the sample application's product `DataGrid`.
- Added dynamic target-currency pricing and column-header updates.

### Exercise 4 — Styling and Templates

- Added country flags to currency drop-down items.
- Kept selected currency values text-only.
- Modernized the control's appearance.
- Improved responsive layout behavior.
- Added customizable styling for individual control parts.
- Used WPF styles, `ControlTemplate`, `TemplateBinding`, `DataTemplate`, and value conversion for presentation.

## Documentation and References

The implementation was developed using the WPF documentation referenced by the exercises, including documentation covering:

- WPF architecture and custom controls
- Dependency properties
- Routed/property-change events
- XAML
- Data binding
- Data templates
- WPF layout
- Visual and logical trees
- Styles and control templates
- `TemplateBinding`
- `ItemTemplateSelector`
- `IValueConverter`
- MVVM
- WPF pack URIs

Additional resources used by the exercises:

- [CurrencyLayer API documentation](https://currencylayer.com/documentation)
- [Country-to-currency mapping](https://gist.github.com/HarishChaudhari/4680482)
- [Country flags repository](https://github.com/hampusborgos/country-flags)

## License

No license is specified by the training exercise. Unless a license is added to the repository, the project should be treated as having no explicit open-source license.
