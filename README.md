# ClaudeWpf Desktop Application

A modern WPF (Windows Presentation Foundation) desktop application built with C# and .NET 8.

## Features

- Clean and modern UI design
- Material Design inspired color scheme
- Responsive layout
- Sample interaction with text input and button click
- Built with MVVM-friendly architecture

## Prerequisites

- Windows OS
- .NET 8.0 SDK or later
- Visual Studio 2022 (or Visual Studio Code with C# extension)

## Getting Started

### Building the Application

1. Open the solution in Visual Studio:
   ```
   ClaudeWpf.sln
   ```

2. Build the solution:
   - Press `Ctrl+Shift+B` or
   - Go to Build → Build Solution

### Running the Application

1. Press `F5` to run in Debug mode, or
2. Press `Ctrl+F5` to run without debugging

Alternatively, using the .NET CLI:
```bash
dotnet build
dotnet run --project ClaudeWpf/ClaudeWpf.csproj
```

## Project Structure

```
ClaudeWpf/
├── ClaudeWpf.sln           # Visual Studio solution file
├── ClaudeWpf/
│   ├── App.xaml            # Application definition and resources
│   ├── App.xaml.cs         # Application code-behind
│   ├── MainWindow.xaml     # Main window UI definition
│   ├── MainWindow.xaml.cs  # Main window code-behind
│   └── ClaudeWpf.csproj    # Project file
└── README.md
```

## Technologies Used

- **WPF** - Windows Presentation Foundation for UI
- **C#** - Primary programming language
- **.NET 8** - Application framework
- **XAML** - UI markup language

## Extending the Application

This is a starter template that you can extend with:

- MVVM pattern implementation
- Data binding
- Commands
- Custom controls
- Additional windows and dialogs
- Database integration
- API consumption
- And much more!

## License

This project is open source and available for modification and distribution.
