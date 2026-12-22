import { HttpErrorResponse } from '@angular/common/http';

/** The API answers in English with a stable code; the screen speaks Portuguese. */
const MESSAGES: Record<string, string> = {
  invalid_credentials: 'E-mail ou senha incorretos.',
  email_already_registered: 'Este e-mail já está cadastrado.',
  validation_failed: 'Confira os dados informados.',
};

export function authErrorMessage(error: HttpErrorResponse): string {
  // The rate limit is applied by the gateway, which sends no code.
  if (error.status === 429) {
    return 'Muitas tentativas. Aguarde um minuto e tente de novo.';
  }

  return MESSAGES[error.error?.code] ?? 'Não foi possível concluir. Tente novamente.';
}
