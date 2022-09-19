using LiteGL.CommonSet;

namespace LiteGL.Model
{
    public class ProfileType : BaseNotify
    {
        public ProfileType(int id, string name, string cnt)
        {
            Id = id;
            Name = name;
            Const = cnt;
        }
        public ProfileType(ProfileType profileType)
        {
            Id = profileType.Id;
            Name = profileType.Name;
            Const = profileType.Const;
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public string Const { get; set; }

        public static bool IsExpertControl(int profileTypeId)
        {
            return profileTypeId == ProfileType.ID_EXPERT || profileTypeId == ProfileType.ID_CONTROL;
        }

        public const int ID_FROM_FILE = 0;
        public const int ID_EXPERT = 1;
        public const int ID_CONTROL = 2;
        public const int ID_PROFILE = 3; // CREATED


    }
}
