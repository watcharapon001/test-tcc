import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTableModule } from '@angular/material/table';
import { MatSnackBarModule } from '@angular/material/snack-bar';
import { Product, ProductService } from '../product.service';
import {
  FormBuilder,
  FormGroup,
  Validators,
  ReactiveFormsModule,
  AbstractControl,
  ValidationErrors,
  ValidatorFn,
} from '@angular/forms';
import { Observable, tap } from 'rxjs';
import { QrCodeModalComponent } from '../../../shared/components/qr-code-modal/qr-code-modal.component';
import { QRCodeComponent } from 'angularx-qrcode';
import { CardComponent } from '../../../shared/components/card/card.component';
import { ConfirmModalComponent } from '../../../shared/components/confirm-modal/confirm-modal.component';
import { MessageService } from '../../../shared/services/message.service';

@Component({
  selector: 'app-list-item',
  standalone: true,
  imports: [
    CommonModule,
    MatTableModule,
    MatSnackBarModule,
    ReactiveFormsModule,
    QrCodeModalComponent,
    QRCodeComponent,
    CardComponent,
    ConfirmModalComponent,
  ],
  templateUrl: './list-item.html',
  styleUrl: './list-item.scss',
})
export class ListItemComponent implements OnInit {
  products: Product[] = [];
  products$!: Observable<Product[]>;
  displayedColumns: string[] = ['id', 'code', 'qrCode', 'delete'];
  productForm!: FormGroup;
  selectedItem: any = null;
  productToDelete: Product | null = null;
  errorMessage: string = '';

  constructor(
    private productService: ProductService,
    private fb: FormBuilder,
    private msg: MessageService,
  ) {}

  ngOnInit(): void {
    this.products$ = this.productService
      .getProducts()
      .pipe(tap((products) => (this.products = products)));
    this.createForm();
  }

  createForm() {
    this.productForm = this.fb.group({
      code: [
        '',
        [
          Validators.required,
          this.duplicateValidator(),
          Validators.maxLength(36),
          Validators.pattern(
            /^[A-Z0-9]{5}-[A-Z0-9]{5}-[A-Z0-9]{5}-[A-Z0-9]{5}-[A-Z0-9]{5}-[A-Z0-9]{5}$/,
          ),
        ],
      ],
    });
  }

  duplicateValidator(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const value = control.value;
      if (!value || !this.products) {
        return null;
      }
      const isDuplicate = this.products.some((p) => p.code === value);
      if (isDuplicate) {
        this.msg.warning('Product Code is dupplicate');
      }
      return isDuplicate ? { duplicate: true } : null;
    };
  }

  onCodeInput(event: any) {
    this.errorMessage = ''; // Clear error message on input
    const input = event.target as HTMLInputElement;
    let value = input.value.toUpperCase().replace(/[^A-Z0-9]/g, '');

    if (value.length > 30) {
      value = value.substring(0, 30);
    }

    const groups = [];
    for (let i = 0; i < value.length; i += 5) {
      groups.push(value.substring(i, i + 5));
    }

    const formatted = groups.join('-');

    // Update the control value without emitting event to avoid loop
    this.productForm.get('code')?.setValue(formatted, { emitEvent: false });

    // Manually handle cursor position if needed, but simple replacement is often enough
    // input.value = formatted;
  }

  addProduct() {
    if (this.productForm.valid) {
      this.errorMessage = ''; // Clear previous errors
      console.log('Product Added:', this.productForm.value);
      this.productService.createProduct(this.productForm.value).subscribe({
        next: (response) => {
          console.log('Product created successfully', response);
          this.products$ = this.productService.getProducts(); // Refresh list
          this.productForm.reset();
          window.location.reload();
        },
        error: (error) => {
          console.error('Error creating product', error);
          if (error.status === 400 && typeof error.error === 'string') {
            this.errorMessage = error.error;
          } else {
            this.errorMessage = 'An error occurred while saving the product.';
          }
        },
      });
    }
  }

  openQr(item: any) {
    this.selectedItem = item;
  }

  closeQr() {
    this.selectedItem = null;
  }

  deleteProduct(element: Product) {
    this.productToDelete = element;
  }

  confirmDelete() {
    if (this.productToDelete) {
      this.productService.deleteProduct(this.productToDelete.id).subscribe({
        next: () => {
          console.log('Product deleted successfully');
          this.products$ = this.productService.getProducts(); // Refresh list
          this.productToDelete = null;
          window.location.reload();
        },
        error: (error) => {
          console.error('Error deleting product', error);
          this.productToDelete = null;
        },
      });
    }
  }

  cancelDelete() {
    this.productToDelete = null;
  }
}
