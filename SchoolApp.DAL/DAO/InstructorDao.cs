

using SchoolApp.DAL.Context;
using SchoolApp.DAL.Entities;
using SchoolApp.DAL.Exception;

namespace SchoolApp.DAL.DAO
{
    public sealed class InstructorDao : BaseDao<Instructor>
    {
        private readonly SchoolContext _context;

        public InstructorDao(SchoolContext context) : base(context)
        {
            _context = context;
        }
        public override void Add(Instructor entity)
        {
            ValidateInstructor(entity: entity, isNew: true);
            base.Add(entity);
        }
        public override void Update(Instructor entity)
        {
            ValidateInstructor(entity: entity);
            base.Update(entity);
        }
        
        private void ValidateInstructor(Instructor entity, bool isNew = false)
        {
            if (entity is null)
                throw new InstructorDbException("Instructor cannot be null.");

            if (string.IsNullOrEmpty(entity.FirstName))
                throw new InstructorDbException("First name cannot be empty.");

            if (entity.FirstName.Length > 50)
                throw new InstructorDbException("First name cannot exceed 50 characters.");

            if (string.IsNullOrEmpty(entity.LastName))
                throw new InstructorDbException("Last name cannot be empty.");

            if (entity.LastName.Length > 50)
                throw new InstructorDbException("Last name cannot exceed 50 characters.");

            if (isNew && _context.Instructors.Any(st => st.Id == entity.Id))
            {
                throw new InstructorDbException("A student with this code already exists.");
            }
        }
    }

}
