using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using sqlite_server.Data;
using sqlite_server.Models;

namespace sqlite_server.Controllers
{
    [RoutePrefix("api/users")]
    public class UsersController : ApiController
    {
        [HttpGet]
        [Route("")]
        public IHttpActionResult Get()
        {
            try
            {
                return Ok(DataRepo.GetUsers());
            }
            catch (Exception e)
            {
                return InternalServerError(e);
            }
        }

        [HttpGet]
        [Route("a")]
        public IHttpActionResult GetA()
        {
            try
            {
                return Ok(DataRepo.GetAlphabetical());
            }
            catch (Exception e)
            {
                return InternalServerError(e);
            }
        }

        // GET /5
        [HttpGet]
        [Route("id/{ID:int}")]
        public IHttpActionResult Get(long id)
        {
            try
            {
                return Ok(DataRepo.GetUserByID(id));
            }
            catch (Exception e)
            {
                return InternalServerError(e);
            }
        }

        [HttpGet]
        [Route("isim/{s}")]
        public IHttpActionResult Get(string s)
        {
            try
            {
                return Ok(DataRepo.SearchByName(s));
            }
            catch (Exception e)
            {
                return InternalServerError(e);
            }
        }

        [HttpGet]
        [Route("del/{ID:int}")]
        public IHttpActionResult Delete(long id)
        {
            try
            {
                return Ok(DataRepo.Delete(id));
            }
            catch (Exception e)
            {
                return InternalServerError(e);
            }
        }

        // POST 
        [HttpPost]
        [Route("add")]
        public IHttpActionResult Post([FromBody] User user)
        {
            try
            {
                DataRepo.AddUsers(user);
                return Ok();
            }
            catch (Exception e)
            {
                return InternalServerError(e);
            }
        } 
    }
}
