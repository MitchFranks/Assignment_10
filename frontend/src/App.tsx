// App Component — The Root of the Application
//
// This is the top-level component that brings everything together.
// In React, you build your UI by composing smaller components together,
// like building blocks. Here, we use:
//   - <Heading /> — displays the page title and description
//   - <BowlerTable /> — fetches data from the API and displays the table
//
// The App component is rendered inside main.tsx, which is the entry point
// that React uses to mount the entire application into the HTML page.

import './App.css';
import Heading from './components/Heading';
import BowlerTable from './components/BowlerTable';

function App() {
  return (
    // We wrap everything in a styled <div> to give the page nice padding and layout.
    // The className="app-container" applies CSS styles defined in App.css.
    <div className="app-container">
      {/* Heading component — shows the page title */}
      <Heading />

      {/* BowlerTable component — fetches and displays bowler data */}
      <BowlerTable />
    </div>
  );
}

export default App;
