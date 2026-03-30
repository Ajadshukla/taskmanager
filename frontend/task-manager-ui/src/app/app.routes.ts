import { Routes } from '@angular/router';
import { TaskFormPageComponent } from './features/task-form/task-form.page';
import { TaskListPageComponent } from './features/task-list/task-list.page';

export const routes: Routes = [
	{
		path: '',
		component: TaskListPageComponent
	},
	{
		path: 'tasks/new',
		component: TaskFormPageComponent
	},
	{
		path: 'tasks/:id/edit',
		component: TaskFormPageComponent
	},
	{
		path: '**',
		redirectTo: ''
	}
];
