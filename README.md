## Installation and Setup

### Requirements

- Windows 10/11, macOS, or Linux
- .NET 10 SDK
- Visual Studio Code or another compatible code editor
- C# extension for Visual Studio Code
- Internet connection for downloading dependencies

### Step 1: Install the Required Software

1. Download and install the .NET 10 SDK: https://dotnet.microsoft.com/download/dotnet/10.0
2. Download and install Visual Studio Code: https://code.visualstudio.com/
3. Open Visual Studio Code and install the C# extension.

### Step 2: Download the Project

1. Open this GitHub repository.
2. Click the **Code** button.
3. Select **Download ZIP**.
4. Extract the downloaded ZIP file to your preferred folder.
5. Open the extracted project folder in Visual Studio Code.

### Step 3: Open the Terminal

Open the integrated terminal in Visual Studio Code:

- **Windows:** Terminal → New Terminal
- **macOS:** Terminal → New Terminal
- **Linux:** Terminal → New Terminal

### Step 4: Install Dependencies

Run the following command:

```bash
dotnet add package Spectre.Console
```

Restore the project dependencies:

```bash
dotnet restore
```

### Step 5: Build and Run the Application

Build the project:

```bash
dotnet build
```

Run the application:

```bash
dotnet run
```

The Community Waste Collection Management System will start in the terminal.

## Data Storage

The application uses text files stored inside a `Data` folder:

- `Users.txt`
- `Households.txt`
- `WasteRecords.txt`
- `Schedules.txt`
- `Barangays.txt`

The application automatically creates the Data folder when it starts.

**Note:** Make sure the project files, including the `.csproj` file and `Program.cs`, are included when downloading or cloning the repository.
