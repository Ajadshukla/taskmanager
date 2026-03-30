import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { RouterLink } from '@angular/router';
import { finalize, timeout } from 'rxjs';

import { TaskItem } from '../../core/models/task.model';
import { TaskApiService } from '../../core/services/task-api.service';

@Component({
  selector: 'app-task-list-page',
  imports: [CommonModule, RouterLink],
  templateUrl: './task-list.page.html',
  styleUrl: './task-list.page.scss'
})
export class TaskListPageComponent implements OnInit {
  private readonly taskApi = inject(TaskApiService);
  private readonly cdr = inject(ChangeDetectorRef);

  tasks: TaskItem[] = [];
  loading = true;
  actionLoadingId: number | null = null;
  errorMessage = '';

  ngOnInit(): void {
    this.loadTasks();
  }

  loadTasks(): void {
    this.loading = true;
    this.errorMessage = '';

    console.log('Fetching tasks...');
    this.taskApi
      .getTasks()
      .pipe(timeout(10000))
      .pipe(finalize(() => {
        console.log('Finalize triggered');
        this.loading = false;
        this.cdr.markForCheck();
      }))
      .subscribe({
        next: (tasks) => {
          console.log('Received tasks:', tasks);
          if (!Array.isArray(tasks)) {
            this.tasks = [];
            this.errorMessage = 'Unexpected API response format.';
            this.cdr.markForCheck();
            return;
          }

          this.tasks = [...tasks].sort((a, b) => b.id - a.id);
          this.cdr.markForCheck();
        },
        error: (error: unknown) => {
          console.error('API Error:', error);
          this.errorMessage = this.getErrorMessage(error, 'Unable to load tasks right now.');
          this.cdr.markForCheck();
        }
      });
  }

  toggleStatus(task: TaskItem): void {
    this.actionLoadingId = task.id;

    this.taskApi
      .updateTask(task.id, {
        title: task.title,
        description: task.description,
        isCompleted: !task.isCompleted
      })
      .pipe(finalize(() => (this.actionLoadingId = null)))
      .subscribe({
        next: () => {
          task.isCompleted = !task.isCompleted;
        },
        error: (error: unknown) => {
          this.errorMessage = this.getErrorMessage(error, 'Status update failed.');
        }
      });
  }

  deleteTask(task: TaskItem): void {
    const confirmed = confirm(`Delete "${task.title}"?`);
    if (!confirmed) {
      return;
    }

    this.actionLoadingId = task.id;

    this.taskApi
      .deleteTask(task.id)
      .pipe(finalize(() => (this.actionLoadingId = null)))
      .subscribe({
        next: () => {
          this.tasks = this.tasks.filter((x) => x.id !== task.id);
        },
        error: (error: unknown) => {
          this.errorMessage = this.getErrorMessage(error, 'Could not delete task.');
        }
      });
  }

  get completedCount(): number {
    return this.tasks.filter((x) => x.isCompleted).length;
  }

  private getErrorMessage(error: unknown, fallback: string): string {
    if (error instanceof HttpErrorResponse) {
      const detail = typeof error.error === 'string' && error.error.trim() ? error.error : error.message;
      return `${fallback} ${detail}`;
    }

    return fallback;
  }
}
