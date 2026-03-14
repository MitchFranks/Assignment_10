// This file defines the TypeScript "interface" for a Bowler.
//
// An interface is like a blueprint — it describes the shape of an object.
// TypeScript uses it to check that you're using the right property names
// and types everywhere in your code. If you misspell "bowlerFirstName"
// as "bowlerFistName", TypeScript will catch that error for you.
//
// These property names must EXACTLY match the JSON keys returned by the API.
// ASP.NET uses camelCase by default when serializing to JSON, so
// "BowlerFirstName" in C# becomes "bowlerFirstName" in JSON.

export interface Bowler {
  bowlerID: number;
  bowlerFirstName: string;
  bowlerMiddleInit: string | null; // Can be null if bowler has no middle initial
  bowlerLastName: string;
  teamName: string;
  bowlerAddress: string;
  bowlerCity: string;
  bowlerState: string;
  bowlerZip: string;
  bowlerPhoneNumber: string;
}
