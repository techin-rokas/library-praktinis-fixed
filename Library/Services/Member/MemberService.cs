using System.Security.Cryptography;
using System.Text;
using Library.Repositories;

namespace Library.Services
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        public MemberService(IMemberRepository memberRepository) { _memberRepository = memberRepository; }

        public List<Entities.Member> GetAll() => _memberRepository.GetAll();
        public Entities.Member Get(int id) => _memberRepository.Get(id);
        public void Delete(int id) => _memberRepository.Delete(id);

        public int Create(string name, string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email is required.");

            Entities.Member member = new()
            {
                Name = name,
                Email = email,
            };
            return _memberRepository.Create(member);
        }
    }
}