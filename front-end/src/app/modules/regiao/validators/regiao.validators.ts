import { AbstractControl, FormArray, ValidationErrors, ValidatorFn } from '@angular/forms';

function valoresPreenchidos(controle: AbstractControl): string[] {
  const array = controle as FormArray;

  return (array.controls || [])
    .map(item => item.value)
    .filter(valor => !!valor);
}

/** Garante a regra "é obrigatório informar ao menos uma cidade na região". */
export const aoMenosUmaCidade: ValidatorFn = (controle: AbstractControl): ValidationErrors | null => {
  return valoresPreenchidos(controle).length > 0 ? null : { aoMenosUmaCidade: true };
};

/** Garante a regra "não pode ser informada a mesma cidade duas ou mais vezes". */
export const semCidadesDuplicadas: ValidatorFn = (controle: AbstractControl): ValidationErrors | null => {
  const valores = valoresPreenchidos(controle);
  const distintos = valores.filter((valor, indice) => valores.indexOf(valor) === indice);

  return distintos.length === valores.length ? null : { cidadesDuplicadas: true };
};
