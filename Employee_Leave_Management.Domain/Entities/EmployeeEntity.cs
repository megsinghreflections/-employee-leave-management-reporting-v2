using Employee_Leave_Management.Domain.Events;
using Employee_Leave_Management.Domain.Events.Employee;
using Employee_Leave_Management.Domain.Exceptions;
using Employee_Leave_Management.Domain.ValueObjects;
using Employee_Leave_Management_Shared.Abstractions.Domains;

namespace Employee_Leave_Management.Domain.Entities;

    public class EmployeeEntity : AggregateRoot<EmployeeEntities>
    {
        private EmployeeEntities _employeeEntities;

        private readonly LinkedList<EmployeeEntities> _items = new();

        internal EmployeeEntity(EmployeeEntities _employeeEntities)
        {
            _employeeEntities = _employeeEntities;
        }

        private EmployeeEntity(EmployeeEntities employeeEntities, LinkedList<EmployeeEntities> items)
           : this(employeeEntities)
        {
            _items = items;
        }
        public EmployeeEntity()
        {

        }

        public void AddItem(EmployeeEntities item)
        {
            var alreadyExists = _items.Any(i => i.FirstName == item.FirstName && i.LastName == item.LastName);

            if (alreadyExists)
            {
                throw new DuplicateEmployeeException(item.FirstName, item.LastName);
            }

            _items.AddLast(item);
            AddEvent(new EmployeeAdded(this, item));
        }


        public void AddItems(IEnumerable<EmployeeEntities> items)
        {
            foreach (var item in items)
            {
                AddItem(item);
            }
        }

        public void TakeItem(int empId)
        {
            var item = GetItem(empId);
            var SampleEntityItem = item with { IsActive = true };

            var node = _items.Find(item);
            if (node is null)
            {
                throw new InvalidEmployeeDetailsException();
            }
            node.Value = SampleEntityItem;
            AddEvent(new EmployeeExists(this, item));
        }

        public void RemoveItem(int empId)
        {
            var item = GetItem(empId);
            _items.Remove(item);
            AddEvent(new EmployeeRemoved(this, item));
        }


        private EmployeeEntities GetItem(int empId)
        {
            var item = _items.SingleOrDefault(i => i.EmpId == empId);

            if (item is null)
            {
                throw new InvalidEmployeeDetailsException();
            }

            return item;
        }        
    }
