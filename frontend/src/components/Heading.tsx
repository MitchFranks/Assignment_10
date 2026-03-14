// Heading Component
//
// This is a simple "presentational" component — its only job is to display
// a heading that describes what the page is about.
//
// Key React Concepts:
// - This is a "functional component" — a plain JavaScript function that returns JSX
// - JSX looks like HTML but it's actually JavaScript that React converts to real DOM elements
// - We export it so other files (like App.tsx) can import and use it

function Heading() {
  return (
    // The <header> tag is a semantic HTML element that tells browsers and
    // screen readers "this is the top/header section of the page"
    <header style={{ textAlign: 'center', marginBottom: '2rem' }}>
      {/* Main title of the page */}
      <h1>Bowling League Directory</h1>

      {/* Subtitle explaining what data is shown */}
      <p style={{ fontSize: '1.1rem', color: '#666' }}>
        Bowler information for the <strong>Marlins</strong> and{' '}
        <strong>Sharks</strong> teams
      </p>
    </header>
  );
}

// We must export the component so it can be imported in App.tsx
export default Heading;
