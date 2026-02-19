import { Injectable } from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';

@Injectable({
  providedIn: 'root',
})
export class MessageService {
  constructor(private snackBar: MatSnackBar) {}

  success(message: string, action?: string, duration: number = 3000) {
    this.snackBar.open(message, action, {
      duration: duration,
      panelClass: ['snackbar-success'], // meaningful class
      horizontalPosition: 'end',
      verticalPosition: 'top',
    });
  }

  error(message: string, action?: string, duration: number = 5000) {
    this.snackBar.open(message, action, {
      duration: duration,
      panelClass: ['snackbar-error'],
      horizontalPosition: 'end',
      verticalPosition: 'top',
    });
  }

  warning(message: string, action?: string, duration: number = 4000) {
    this.snackBar.open(message, action, {
      duration: duration,
      panelClass: ['snackbar-warning'],
      horizontalPosition: 'end',
      verticalPosition: 'top',
    });
  }

  info(message: string, action?: string, duration: number = 3000) {
    this.snackBar.open(message, action, {
      duration: duration,
      panelClass: ['snackbar-info'],
      horizontalPosition: 'end',
      verticalPosition: 'top',
    });
  }
}
