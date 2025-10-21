# Name Scramble - Blazor Web Application

A beautiful, interactive web application that takes a user's name and generates all possible English words that can be formed from the letters in their name.

## Features

- **Interactive Name Input**: Clean, centered input field for entering names
- **Word Generation**: Finds all possible English words that can be formed from the name's letters
- **Word Length Filter**: Filter results by minimum word length (3-6 letters)
- **Beautiful Gradient Background**: Modern gradient background with glass-morphism effects
- **Responsive Design**: Works perfectly on both desktop and mobile devices
- **Modern UI**: Glass-morphism design with smooth animations and transitions

## Technology Stack

- **C# ASP.NET Core 8.0**
- **Blazor Server** for interactive web components
- **Modern CSS3** with animations and responsive design
- **Glass-morphism UI** design pattern

## How to Run

1. **Prerequisites**: Ensure you have .NET 8.0 SDK installed
2. **Navigate** to the project directory
3. **Run** the application:
   ```bash
   dotnet run
   ```
4. **Open** your browser and navigate to:
   - **HTTPS**: `https://localhost:59682`
   - **HTTP**: `http://localhost:59683`

## Current Status

✅ **Fully Functional** - All features are working as expected!

### Testing the Application
1. Open the application in your browser
2. Enter a name (e.g., "Richard", "John", "Sarah")
3. Optionally adjust the minimum word length filter (3-6 letters)
4. Click "Generate Words" button or press Enter
5. View the generated words organized in a responsive grid

## Project Structure

```
NameScramble/
├── Components/
│   ├── App.razor              # Main app component
│   ├── Routes.razor           # Routing configuration
│   ├── _Imports.razor         # Global imports
│   ├── Layout/
│   │   └── MainLayout.razor   # Main layout with star field
│   └── Pages/
│       └── Home.razor         # Main page with word generation logic
├── Services/
│   └── WordDictionaryService.cs # Word generation service
├── wwwroot/
│   ├── NameScramble.styles.css # Global styles with star field animation
│   └── favicon.png            # Application favicon
├── Program.cs                 # Application entry point
├── NameScramble.csproj       # Project file
└── README.md                 # This file
```

## Key Features Explained

### Word Generation Logic
The application uses a comprehensive English word dictionary to find all possible words that can be formed from the letters in a given name:

1. **Input Processing**: Converts name to lowercase and removes non-alphabetic characters
2. **Letter Combination**: Uses recursive algorithm to generate all possible letter combinations
3. **Dictionary Lookup**: Filters combinations against a curated English word dictionary
4. **Length Filtering**: Allows filtering by minimum word length (3-6 letters)
5. **Results Display**: Shows found words in a responsive grid layout

### Word Dictionary Service
- **Comprehensive Dictionary**: Contains 1000+ common English words
- **Efficient Search**: Uses HashSet for O(1) lookup performance
- **Case Insensitive**: Handles both uppercase and lowercase input
- **Extensible**: Easy to add more words to the dictionary

### Responsive Design
- Mobile-first approach
- Flexible grid system
- Touch-friendly interface elements
- Optimized for screens from 320px to 4K

## Customization

### Adding New Words
Edit the `_wordDictionary` HashSet in `Services/WordDictionaryService.cs` to add more English words to the dictionary.

### Styling Changes
Modify `wwwroot/NameScramble.styles.css` to customize:
- Color scheme
- Animation timing
- Layout spacing
- Typography
- Button styles
- Word grid layout

## Browser Support

- Chrome 90+
- Firefox 88+
- Safari 14+
- Edge 90+

## License

This project is open source and available under the MIT License.

