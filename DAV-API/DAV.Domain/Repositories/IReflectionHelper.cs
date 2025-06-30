using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections;
using System.Linq.Expressions;
using System.Reflection;

namespace DAV.Domain.Repositories
{
    public interface IReflectionHelper
    {
        IList Query(string modelName, string idPropertyName, LambdaExpression lambdaExpression);
        IList Query(string modelName, string idPropertyName, List<object> idValues);
        Dictionary<string, object> DictionaryFormType(object atype);
        object GetFkValue(Property prop, string excelValue);
        Expression CreateExpression(ParameterExpression paramExpression, string propertyName);
        TypeInfo GetClrType(string entityType);
        TypeInfo GetModelFromName(string className);
        IList Queries(string modelName, Func<object, bool> p);
        string GetPrincipalTypeDisplayAttr(dynamic value, string type);
        List<string> GetValueProperties(string type);
        void GetEnumerationValue(string modelFullName, string propName, ref string orgValue);
    }
}
