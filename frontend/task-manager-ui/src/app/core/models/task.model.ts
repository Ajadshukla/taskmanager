export interface TaskItem {
  id: number;
  title: string;
  description: string | null;
  isCompleted: boolean;
  createdAt: string | null;
  updatedAt: string | null;
}

export interface CreateTaskRequest {
  title: string;
  description?: string | null;
  isCompleted?: boolean;
}

export interface UpdateTaskRequest {
  title: string;
  description?: string | null;
  isCompleted: boolean;
}
