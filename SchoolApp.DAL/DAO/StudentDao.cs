using SchoolApp.DAL.Context;
using SchoolApp.DAL.Entities;
using SchoolApp.DAL.Exception;

namespace SchoolApp.DAL.DAO
{
    public sealed class StudentDao : BaseDao<Student>
    {
        private readonly SchoolContext _context;

        public StudentDao(SchoolContext context) : base(context)
        {
            _context = context;
        }

        public override void Add(Student entity)
        {
            ValidateStudent(entity, true);
            base.Add(entity);
        }

        public override void Update(Student entity)
        {
            ValidateStudent(entity);
            base.Update(entity);
        }

        private void ValidateStudent(Student entity, bool isNew = false)
        {
            if (entity is null)
                throw new StudentDbException("Student cannot be null.");

            if (string.IsNullOrEmpty(entity.FirstName))
                throw new StudentDbException("First name cannot be empty.");

            if (entity.FirstName.Length > 50)
                throw new StudentDbException("First name cannot exceed 50 characters.");

            if (string.IsNullOrEmpty(entity.LastName))
                throw new StudentDbException("Last name cannot be empty.");

            if (entity.LastName.Length > 50)
                throw new StudentDbException("Last name cannot exceed 50 characters.");

            if (string.IsNullOrEmpty(entity.Code))
                throw new StudentDbException("Code cannot be empty.");

            if (entity.Code.Length > 10)
                throw new StudentDbException("Code cannot exceed 10 characters.");

            if (isNew && _context.Students.Any(st => st.Code == entity.Code))
            {
                throw new StudentDbException("A student with this code already exists.");
            }
        }
    }
}