import { URL_API } from "../constants";

export interface Agent {
  id: number;
  username: string;
  status: string;
}

async function login(username: string, password: string): Promise<Agent> {
  const res = await fetch(`${URL_API}/auth/login`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    credentials: "include",
    body: JSON.stringify({ username, password }),
  });

  if (!res.ok) {
    const body = await res.json().catch(() => ({}));
    throw new Error((body as { error?: string }).error ?? "Login failed");
  }

  return res.json();
}

async function logout(): Promise<void> {
  await fetch(`${URL_API}/auth/logout`, {
    method: "POST",
    credentials: "include",
  });
}

async function me(): Promise<Agent | null> {
  const res = await fetch(`${URL_API}/auth/me`, {
    credentials: "include",
  });
  if (!res.ok) return null;
  return res.json();
}

export default { login, logout, me };
