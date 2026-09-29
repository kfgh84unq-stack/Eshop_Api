using Common.Domain;
using Common.Domain.Exceptions;
using Shop.Domain.UserAgg.Enums;

namespace Shop.Domain.UserAgg
{
    public class Wallet : BaseEntity
    {
       
        public long UserId { get; internal set; }
        public int Price { get; private set; }
        public string Description { get; private set; }
        public bool IsFinally { get; private set; }
        public DateTime? FinallyDate { get; private set; }
        public WalletType Type { get; private set; }

        public Wallet(int price, string discription, bool isFinally, WalletType type)
        {
            if (price < 500)
                throw new InvalidDomainDataException();
            Price = price;
            Description = discription;
            IsFinally = isFinally;
            Type = type;
            if (isFinally)
                FinallyDate = DateTime.Now;
        }


        public void Finally(string refCode)
        {
            IsFinally = true;
            FinallyDate = DateTime.Now;
            Description += $"کد پیگیری :{refCode}";
        }
        public void Finally()
        {
            IsFinally = true;
            FinallyDate = DateTime.Now;
        }
    }
}
