export enum SetupAssistantStatus {
  NotStarted = 1,
  InProgress = 2,
  Completed = 3
}

export enum SetupAssistantStep {
  Welcome = 1,
  SalonInformation = 2,
  CategoriesAndServices = 3,
  Employees = 4,
  WorkingHours = 5,
  Summary = 6
}

export enum SetupAssistantProgressAction {
  Start = 1,
  ChangeStep = 2,
  Defer = 3,
  Resume = 4,
  Complete = 5
}

export interface MySalonResponse {
  id: string;
  name: string;
  slug: string;
  phoneNumber: string | null;
  email: string | null;
  address: string | null;
  description: string | null;
  isPublished: boolean;
  createdAt: string;
  setupAssistantStatus: SetupAssistantStatus;
  currentSetupStep: SetupAssistantStep | null;
  setupCompletedAt: string | null;
  isSetupDeferred: boolean;
}

export interface UpdateSetupAssistantProgressRequest {
  action: SetupAssistantProgressAction;
  step: SetupAssistantStep | null;
}

export interface UpdateSalonRequest {
  name: string;
  phoneNumber: string | null;
  email: string | null;
  address: string | null;
  description: string | null;
}

export interface ChangeSalonSlugRequest {
  slug: string;
}
