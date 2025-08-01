import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { DataTableComponent } from "../../shared/data-table-component/data-table-component";
import { AuthService } from '../../services/auth/auth.service';
import { ColorService } from '../../services/color/color-service';
import { ColorModel } from '../../models/color.model';

@Component({
  selector: 'app-colors',
  standalone: true,
  imports: [DataTableComponent, ReactiveFormsModule],
  templateUrl: './colors.html',
  styleUrl: './colors.css'
})
export class Colors implements OnInit {
  colorData: ColorModel[] = [];
  isAdmin = false;
  showAddForm = false;

  colorForm: FormGroup = new FormGroup({
    colorName: new FormControl('', Validators.required)
  });

  columns = [
    { key: 'colorId', label: 'Id' },
    { key: 'name', label: 'Name' }
  ];

  actions = [
    { key: 'delete', label: 'Delete', icon: 'bi bi-trash', showIf: (c: any) => !c.disabled }
  ];

  constructor(
    private authService: AuthService,
    private colorService: ColorService
  ) {}

  ngOnInit(): void {
    this.loadColors();
    this.isAdmin = this.authService.isAdmin();
  }

  loadColors() {
    this.colorService.getAll({ page: 1, pageSize: 100 }).subscribe({
      next: (data: any) => {
        this.colorData = data.$values;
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
      this.colorService.delete(row.colorId).subscribe({
        next: () => {
          this.loadColors();
        }
      });
    }
  }

  handlePageChange(page: number) {
    // Add pagination support here if needed
  }

  onSubmit() {
    if (this.colorForm.valid) {
      this.colorService.create(this.colorForm.value).subscribe({
        next: () => {
          alert('Added Color');
          this.loadColors();
          this.colorForm.reset();
          this.showAddForm = false;
        }
      });
    }
  }
}
