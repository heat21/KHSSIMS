using NetArchTest.Rules;
using DAV.Application;
using DAV.Domain;
using DAV.Infrastructure;
using DAV.API;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestPlatform.TestHost;

namespace DAV.Test
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void Test1()
        {
            Assert.Pass();
        }

        [Test]
        public void Test2()
        {
            //Arrange
            var assembly = typeof(Domain.Common.Auditable).Assembly;
            //Act
            var result = Types.InAssembly(assembly)
                .Should()
                .NotHaveDependencyOn("Application")
                .And()
                .HaveDependencyOn("Presentation")
                .And()
                .NotHaveDependencyOn("Infrastructure")
                .And()
                .NotHaveDependencyOn("WebAPI")
                .GetResult();
            //Assert
            Assert.True(result.IsSuccessful);
        }
    }
}