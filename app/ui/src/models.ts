// Raw shape returned by GET /api/agents
export type FlatAgent = {
  id: number;
  parentId: number | null;
  firstName: string;
  lastName: string;
  phoneNumber: string;
  username: string;
  status: string;
};

// Tree node used throughout the UI
export type AgentReferral = {
  id: number;
  parentId: number | null;
  fullName: string;
  username: string;
  phone: string;
  status: string;
  referrals: AgentReferral[];
};