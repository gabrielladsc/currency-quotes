export interface Session {
  accessToken: string;
  expiresAt: string;
  user: { name: string; email: string };
}
