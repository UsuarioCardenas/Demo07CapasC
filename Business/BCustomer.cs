using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data;
using Entity;

namespace Business
{
    public class BCustomer
    {
        public List<Customer> Read()
        {
            //Llamar a la capa de datos
            var customers = (new DCustomer()).Read();
            return customers;
        }

        public bool Create(Customer customer)
        {
            // Validaciones de negocio
            if (string.IsNullOrWhiteSpace(customer.Name))
            {
                return false;
            }

            // Llamar a la capa de datos
            var dataCustomer = new DCustomer();
            return dataCustomer.Create(customer);
        }

        public bool Update(Customer customer)
        {
            // Validaciones de negocio
            if (customer.CustomerId <= 0 || string.IsNullOrWhiteSpace(customer.Name))
            {
                return false;
            }

            // Llamar a la capa de datos
            var dataCustomer = new DCustomer();
            return dataCustomer.Update(customer);
        }

        public bool Delete(int customerId)
        {
            // Validación de negocio
            if (customerId <= 0)
            {
                return false;
            }

            // Llamar a la capa de datos
            var dataCustomer = new DCustomer();
            return dataCustomer.Delete(customerId);
        }

        public Customer GetById(int customerId)
        {
            if (customerId <= 0)
            {
                return null;
            }

            var dataCustomer = new DCustomer();
            return dataCustomer.GetById(customerId);
        }
    }
}