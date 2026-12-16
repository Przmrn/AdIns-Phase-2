namespace AdIns.Template.DTO.Response.Generic
{
    public class ResGenericParamObj
    {
        public ResGenericParamObj(string name, bool isNullable, bool isPrimaryKey, bool isUniqueTrxNo)
        {
            Name = name;
            IsNullable = isNullable;
            IsPrimaryKey = isPrimaryKey;
            IsUniqueTrxNo = isUniqueTrxNo;
        }

        public string Name { get; set; }
        public bool IsNullable { get; set; }
        public bool IsPrimaryKey { get; set; }
        public bool IsUniqueTrxNo { get; set; }
    }
}
