import { CommonModule } from '@angular/common';
import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';

import { TaskApiService } from '../../core/services/task-api.service';

@Component({
  selector: 'app-task-form-page',
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './task-form.page.html',
  styleUrl: './task-form.page.scss'
})
export class TaskFormPageComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly taskApi = inject(TaskApiService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly cdr = inject(ChangeDetectorRef);

  readonly form = this.fb.group({
    title: ['', [Validators.required, Validators.maxLength(255)]],
    description: ['', [Validators.maxLength(500)]],
    isCompleted: [false]
  });

  isEditMode = false;
  taskId: number | null = null;
  loading = false;
  submitting = false;
  errorMessage = '';

  ngOnInit(): void {
    const idParam = this.route.snapshot.paramMap.get('id');
    if (!idParam) {
      return;
    }

    this.taskId = Number(idParam);
    this.isEditMode = true;
    this.loading = true;

    this.taskApi
      .getTaskById(this.taskId)
      .pipe(finalize(() => {
        this.loading = false;
        this.cdr.markForCheck();
      }))
      .subscribe({
        next: (task) => {
          this.form.patchValue({
            title: task.title,
            description: task.description ?? '',
            isCompleted: task.isCompleted
          });
          this.cdr.markForCheck();
        },
        error: () => {
          this.errorMessage = 'Could not load this task.';
          this.cdr.markForCheck();
        }
      });
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const title = this.form.controls.title.value?.trim() ?? '';
    const description = this.form.controls.description.value?.trim() || null;
    const isCompleted = this.form.controls.isCompleted.value ?? false;

    if (!title) {
      this.form.controls.title.setErrors({ required: true });
      return;
    }

    this.submitting = true;
    this.errorMessage = '';
    this.cdr.markForCheck();

    if (this.isEditMode && this.taskId !== null) {
      this.taskApi
        .updateTask(this.taskId, { title, description, isCompleted })
        .pipe(finalize(() => {
          this.submitting = false;
          this.cdr.markForCheck();
        }))
        .subscribe({
          next: () => {
            this.router.navigateByUrl('/');
            this.cdr.markForCheck();
          },
          error: () => {
            this.errorMessage = 'Update failed. Please retry.';
            this.cdr.markForCheck();
          }
        });
      return;
    }

    this.taskApi
      .createTask({ title, description, isCompleted })
      .pipe(finalize(() => {
        this.submitting = false;
        this.cdr.markForCheck();
      }))
      .subscribe({
        next: () => {
          this.router.navigateByUrl('/');
          this.cdr.markForCheck();
        },
        error: () => {
          this.errorMessage = 'Creation failed. Please retry.';
          this.cdr.markForCheck();
        }
      });
  }
}
