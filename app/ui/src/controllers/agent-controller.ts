import { URL_API } from "../constants";
import type { FlatAgent } from "../models";

async function getAll(): Promise<FlatAgent[]> {
  const res = await fetch(`${URL_API}/agents`, { credentials: "include" });
  if (!res.ok) return [];
  return res.json();
}

async function create(data: {
  firstName: string;
  lastName: string;
  phoneNumber: string;
  username: string;
  password: string;
  confirmPassword: string;
  parentId: number | null;
}): Promise<void> {
  const res = await fetch(`${URL_API}/agents`, {
    method: "POST",
    credentials: "include",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(data),
  });
  if (!res.ok) {
    const body = await res.json().catch(() => ({}));
    throw new Error((body as { error?: string }).error ?? "Failed to create agent");
  }
}

async function deleteAgent(id: number): Promise<void> {
  const res = await fetch(`${URL_API}/agents/${id}`, {
    method: "DELETE",
    credentials: "include",
  });
  if (!res.ok) throw new Error("Failed to delete agent");
}

export default { getAll, create, delete: deleteAgent };
