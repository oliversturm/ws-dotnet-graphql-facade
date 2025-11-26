import "@testing-library/jest-dom";
import { cleanup } from "@testing-library/react";
import { afterEach } from "vitest";

// Cleanup after each test
afterEach(() => {
	cleanup();
});

// Mock environment variables for tests
process.env.VITE_PUBLIC_QUERY_SERVICE_URL = "http://localhost/graphql";
process.env.VITE_PUBLIC_QUERY_SERVICE_SUBSCRIPTION_URL =
	"ws://localhost/graphql";
process.env.VITE_PUBLIC_SOCIAL_COMMENTS_URL =
	"http://localhost/social-comments";
