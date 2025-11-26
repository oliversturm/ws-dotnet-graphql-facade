import {
  ApolloClient,
  ApolloProvider,
  createHttpLink,
  InMemoryCache,
  split,
} from "@apollo/client";
import { loadErrorMessages, loadDevMessages } from "@apollo/client/dev";
import { onError } from "@apollo/client/link/error";
import { GraphQLWsLink } from "@apollo/client/link/subscriptions";
import { createClient } from "graphql-ws";
import { getMainDefinition } from "@apollo/client/utilities";
import { typePolicies } from "./typePolicies.js";

if (import.meta.env.DEV) {
  loadDevMessages();
  loadErrorMessages();
}

// Use dynamic URLs based on current origin for better portability
// This works in development (localhost), E2E tests (Docker), and production
const getGraphQLUrl = () => {
  // If env var is set and is absolute URL, use it
  const envUrl = import.meta.env.VITE_PUBLIC_QUERY_SERVICE_URL;
  if (envUrl && (envUrl.startsWith('http://') || envUrl.startsWith('https://'))) {
    return envUrl;
  }
  // Otherwise, use relative path (works through proxy)
  return '/graphql';
};

const getGraphQLWsUrl = () => {
  // If env var is set and is absolute URL, use it
  const envUrl = import.meta.env.VITE_PUBLIC_QUERY_SERVICE_SUBSCRIPTION_URL;
  if (envUrl && (envUrl.startsWith('ws://') || envUrl.startsWith('wss://'))) {
    return envUrl;
  }
  // Otherwise, construct from current origin
  const protocol = window.location.protocol === 'https:' ? 'wss:' : 'ws:';
  return `${protocol}//${window.location.host}/graphql`;
};

const httpLink = createHttpLink({
  uri: getGraphQLUrl(),
});

const wsLink = new GraphQLWsLink(
  createClient({
    url: getGraphQLWsUrl(),
  }),
);

const splitLink = split(
  ({ query }) => {
    const definition = getMainDefinition(query);
    return (
      definition.kind === "OperationDefinition" &&
      definition.operation === "subscription"
    );
  },
  wsLink,
  httpLink,
);

const errorLink = onError(({ graphQLErrors, networkError }) => {
  if (graphQLErrors) {
    graphQLErrors.forEach(({ message, path }) => {
      console.error(`[GraphQL error]: Message: ${message}, Path: ${path}`);
    });
  }

  if (networkError?.result?.errors) {
    networkError.result.errors.forEach((err) =>
      console.error(`[GraphQL error via networkError]: ${err.message}`),
    );
  } else if (networkError) {
    console.error(`[Network error]: ${networkError}`);
  }
});

const client = new ApolloClient({
  link: errorLink.concat(splitLink),
  cache: new InMemoryCache({
    typePolicies,
  }),
  defaultOptions: {
    watchQuery: {
      errorPolicy: "all",
    },
    query: {
      errorPolicy: "all",
    },
  },
  devtools: {
    enabled: true,
  },
});

export const ApolloWrapper = ({ children }) => (
  <ApolloProvider client={client}>{children}</ApolloProvider>
);
