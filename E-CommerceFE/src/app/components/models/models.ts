import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { DataTableComponent } from '../../shared/data-table-component/data-table-component';
import { NewModel } from '../../models/models.model';
import { ModelService } from '../../services/model/model-service';
import { AuthService } from '../../services/auth/auth.service';

@Component({
  selector: 'app-models',
  standalone: true,
  imports: [DataTableComponent, ReactiveFormsModule],
  templateUrl: './models.html',
  styleUrl: './models.css'
})
export class Models implements OnInit {
  modelData: NewModel[] = [];
  isAdmin = false;
  showAddForm = false;

  modelForm: FormGroup = new FormGroup({
    modelName: new FormControl('', Validators.required)
  });

  columns = [
    { key: 'modelId', label: 'Id' },
    { key: 'name', label: 'Name' }
  ];

  actions = [
    { key: 'delete', label: 'Delete', icon: 'bi bi-trash', showIf: (m: any) => !m.disabled }
  ];

  constructor(
    private authService: AuthService,
    private modelService: ModelService
  ) {}

  ngOnInit(): void {
    this.loadModels();
    this.isAdmin = this.authService.isAdmin();
  }

  loadModels(page?: number) {
    this.modelService.getAll({ page: page ?? 1, pageSize: 100 }).subscribe({
      next: (data: any) => {
        this.modelData = data.$values;
      },
      error: (err) => alert(err.message)
    });
  }

  handleAdd() {
    this.showAddForm = !this.showAddForm;
  }

  handleCancel() {
    this.showAddForm = false;
  }

  handleAction({ action, row }: any) {
    if (action === 'delete' && confirm('Are you sure you want to delete?')) {
      this.modelService.delete(row.modelId).subscribe({
        next: () => {
          this.loadModels();
        }
      });
    }
  }
  onSubmit() {
    if (this.modelForm.valid) {
      this.modelService.create(this.modelForm.value).subscribe({
        next: () => {
          alert('Added Model');
          this.loadModels();
          this.modelForm.reset();
          this.showAddForm = false;
        }
      });
    }
  }
}
