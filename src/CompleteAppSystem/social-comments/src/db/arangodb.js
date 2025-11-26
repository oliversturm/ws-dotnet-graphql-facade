import { Database } from 'arangojs';

const ARANGO_HOST = process.env.ARANGO_HOST || 'arangodb';
const ARANGO_PORT = process.env.ARANGO_PORT || '8529';
const ARANGO_USER = process.env.ARANGO_USER || 'root';
const ARANGO_PASSWORD = process.env.ARANGO_PASSWORD || 'openSesame';
const DB_NAME = 'social_comments';
const COLLECTION_NAME = 'comments';

// Create database connection - start with _system database
let db = new Database({
  url: `http://${ARANGO_HOST}:${ARANGO_PORT}`,
  databaseName: '_system',
  auth: { username: ARANGO_USER, password: ARANGO_PASSWORD },
});

// Initialize database and collection with retry logic
export async function initializeDatabase(maxRetries = 10, retryDelay = 2000) {
  let lastError;

  for (let attempt = 1; attempt <= maxRetries; attempt++) {
    try {
      console.log(`ArangoDB connection attempt ${attempt}/${maxRetries}...`);

      // Check if database exists
      const databases = await db.listDatabases();
      if (!databases.includes(DB_NAME)) {
        console.log(`Creating database: ${DB_NAME}`);
        await db.createDatabase(DB_NAME);
      }

      // Create a new connection to our target database
      db = new Database({
        url: `http://${ARANGO_HOST}:${ARANGO_PORT}`,
        databaseName: DB_NAME,
        auth: { username: ARANGO_USER, password: ARANGO_PASSWORD },
      });

      const collections = await db.listCollections();
      const collectionExists = collections.some(c => c.name === COLLECTION_NAME);

      if (!collectionExists) {
        console.log(`Creating collection: ${COLLECTION_NAME}`);
        await db.createCollection(COLLECTION_NAME);
      }

      console.log('ArangoDB initialized successfully');
      return; // Success!
    } catch (error) {
      lastError = error;
      console.error(`ArangoDB connection attempt ${attempt} failed:`, error.message);

      if (attempt < maxRetries) {
        const delay = retryDelay * attempt; // Exponential backoff
        console.log(`Retrying in ${delay}ms...`);
        await new Promise(resolve => setTimeout(resolve, delay));
      }
    }
  }

  // All retries exhausted
  console.error(`Failed to connect to ArangoDB after ${maxRetries} attempts`);
  throw lastError;
}

// Helper to generate random color
const generateColor = () => {
  const hue = Math.floor(Math.random() * 360);
  const saturation = 65 + Math.floor(Math.random() * 20); // 65-85%
  const lightness = 50 + Math.floor(Math.random() * 15);  // 50-65%
  return `hsl(${hue}, ${saturation}%, ${lightness}%)`;
};

// Store viewname colors in memory (shared across connections)
const viewnameColors = new Map();

export const getViewnameColor = (viewname) => {
  if (!viewnameColors.has(viewname)) {
    viewnameColors.set(viewname, generateColor());
  }
  return viewnameColors.get(viewname);
};

// Create a new comment
export async function createComment({ context, viewname, comment, color }) {
  const collection = db.collection(COLLECTION_NAME);

  const doc = {
    Context: context,
    Viewname: viewname,
    Comment: comment,
    Color: color,
    CreatedAt: new Date().toISOString(),
    UpdatedAt: new Date().toISOString(),
  };

  const result = await collection.save(doc);

  return {
    id: result._key,
    context,
    viewname,
    comment,
    color,
    createdAt: doc.CreatedAt,
    updatedAt: doc.UpdatedAt,
  };
}

// Update an existing comment
export async function updateComment(id, commentText) {
  const collection = db.collection(COLLECTION_NAME);

  // Get existing document
  const doc = await collection.document(id);

  // Update fields
  const updated = {
    ...doc,
    Comment: commentText,
    UpdatedAt: new Date().toISOString(),
  };

  await collection.update(id, { Comment: commentText, UpdatedAt: updated.UpdatedAt });

  return {
    id,
    context: doc.Context,
    viewname: doc.Viewname,
    comment: commentText,
    color: doc.Color,
    createdAt: doc.CreatedAt,
    updatedAt: updated.UpdatedAt,
  };
}

export { db };
