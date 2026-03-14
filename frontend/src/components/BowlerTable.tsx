// BowlerTable Component
//
// This component fetches bowler data from the ASP.NET API and displays it
// in a nicely formatted HTML table.
//
// Key React Concepts Used Here:
// - useState: A "hook" that lets a component remember values between renders.
//   When state changes, React automatically re-renders the component.
// - useEffect: A hook that runs code when the component first appears on screen
//   (or when specified dependencies change). Perfect for fetching data from an API.
// - fetch(): The browser's built-in way to make HTTP requests (like calling our API).
// - TypeScript generics: useState<Bowler[]> tells TypeScript "this state will hold
//   an array of Bowler objects," giving us autocomplete and type checking.

import { useState, useEffect, type CSSProperties } from 'react';
import type { Bowler } from '../types/Bowler';

function BowlerTable() {
  // ===== STATE VARIABLES =====
  // useState returns a pair: [currentValue, functionToUpdateIt]
  // React re-renders the component whenever you call the setter function.

  // bowlers: holds the array of bowler objects fetched from the API
  // setBowlers: function to update the bowlers array (triggers re-render)
  const [bowlers, setBowlers] = useState<Bowler[]>([]);

  // loading: tracks whether we're still waiting for the API response
  const [loading, setLoading] = useState<boolean>(true);

  // error: holds any error message if the API call fails
  const [error, setError] = useState<string | null>(null);

  // ===== FETCH DATA ON COMPONENT MOUNT =====
  // useEffect with an empty dependency array [] runs ONCE when the component
  // first mounts (appears on screen). This is the perfect place to fetch data.
  useEffect(() => {
    // Define an async function inside useEffect because useEffect itself
    // cannot be async (React rule). We define it here then immediately call it.
    const fetchBowlers = async () => {
      try {
        // fetch() sends an HTTP GET request to our ASP.NET API.
        // The URL is relative because Vite's proxy forwards /api requests
        // to the backend server (configured in vite.config.ts).
        const response = await fetch('http://localhost:5196/api/bowlers');

        // Check if the response was successful (status code 200-299)
        if (!response.ok) {
          throw new Error(`HTTP error! status: ${response.status}`);
        }

        // Parse the JSON response body into a JavaScript array of Bowler objects
        const data: Bowler[] = await response.json();

        // Update state with the fetched data — this triggers a re-render
        // so the table will display the bowlers
        setBowlers(data);
      } catch (err) {
        // If anything goes wrong (network error, bad response, etc.),
        // save the error message so we can display it to the user
        setError(
          err instanceof Error ? err.message : 'An unknown error occurred'
        );
      } finally {
        // Whether the fetch succeeded or failed, we're done loading
        setLoading(false);
      }
    };

    // Actually call the async function we just defined
    fetchBowlers();
  }, []); // Empty array = run this effect only once on mount

  // ===== CONDITIONAL RENDERING =====
  // Show different UI depending on the current state

  // If still loading, show a loading message
  if (loading) {
    return <p style={{ textAlign: 'center' }}>Loading bowler data...</p>;
  }

  // If there was an error, show the error message
  if (error) {
    return (
      <p style={{ textAlign: 'center', color: 'red' }}>
        Error loading data: {error}
      </p>
    );
  }

  // ===== HELPER FUNCTION =====
  // Format the bowler's full name by combining first, middle initial, and last.
  // If the middle initial is null, we skip it.
  const formatName = (bowler: Bowler): string => {
    const parts = [bowler.bowlerFirstName];

    // Only add middle initial if it exists
    if (bowler.bowlerMiddleInit) {
      parts.push(bowler.bowlerMiddleInit + '.');
    }

    parts.push(bowler.bowlerLastName);

    // Join all parts with a space: "Barbara Fournier" or "John A. Kennedy"
    return parts.join(' ');
  };

  // ===== RENDER THE TABLE =====
  return (
    <div style={{ overflowX: 'auto' }}>
      {/* overflowX: 'auto' adds horizontal scrolling on small screens */}

      <table
        style={{
          width: '100%',
          borderCollapse: 'collapse',
          fontSize: '0.95rem',
        }}
      >
        {/* Table Header — defines the column names */}
        <thead>
          <tr
            style={{
              backgroundColor: '#2c3e50',
              color: 'white',
            }}
          >
            <th style={thStyle}>Bowler Name</th>
            <th style={thStyle}>Team</th>
            <th style={thStyle}>Address</th>
            <th style={thStyle}>City</th>
            <th style={thStyle}>State</th>
            <th style={thStyle}>Zip</th>
            <th style={thStyle}>Phone Number</th>
          </tr>
        </thead>

        {/* Table Body — one row per bowler */}
        <tbody>
          {/* .map() loops over each bowler and creates a <tr> for each one.
              This is how you render lists in React — you transform an array
              of data into an array of JSX elements. */}
          {bowlers.map((bowler, index) => (
            // key={bowler.bowlerID} helps React efficiently update the DOM.
            // Every list item needs a unique "key" prop.
            <tr
              key={bowler.bowlerID}
              style={{
                backgroundColor: index % 2 === 0 ? '#f8f9fa' : '#ffffff',
                borderBottom: '1px solid #dee2e6',
              }}
            >
              <td style={tdStyle}>{formatName(bowler)}</td>
              <td style={tdStyle}>{bowler.teamName}</td>
              <td style={tdStyle}>{bowler.bowlerAddress}</td>
              <td style={tdStyle}>{bowler.bowlerCity}</td>
              <td style={tdStyle}>{bowler.bowlerState}</td>
              <td style={tdStyle}>{bowler.bowlerZip}</td>
              <td style={tdStyle}>{bowler.bowlerPhoneNumber}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

// ===== SHARED STYLES =====
// Defined outside the component so they aren't recreated on every render.
// These are CSS-in-JS style objects that React applies as inline styles.

const thStyle: CSSProperties = {
  padding: '12px 16px',
  textAlign: 'left',
  fontWeight: 600,
};

const tdStyle: CSSProperties = {
  padding: '10px 16px',
  color: '#333',
};

export default BowlerTable;
