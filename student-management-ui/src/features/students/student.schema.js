import * as Yup from 'yup';

export const studentSchema = Yup.object({
  name: Yup.string().required('Name is required'),
  email: Yup.string().email('Enter a valid email').required('Email is required'),
  age: Yup.number()
    .typeError('Age must be a number')
    .min(1, 'Age must be greater than 0')
    .required('Age is required'),
  course: Yup.string().required('Course is required'),
});
