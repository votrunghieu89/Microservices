using ListService.DAL;
using ListService.Model;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace ListService.Controllers
{
    public class TestRabbitMQControler : ControllerBase
    {
        private readonly RabbitMQDAL _rbqm;
        public TestRabbitMQControler(RabbitMQDAL rbqm)
        {
            _rbqm = rbqm;
        }
        [HttpPost("test-rabbitmq")]
        public IActionResult TestRabbitMQ([FromBody] ListModel list)
        {
            try
            {
                string json = JsonSerializer.Serialize(list);
                _rbqm.SendMessage(json);
                return Ok("✅ RabbitMQ message sent successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"❌ Error sending RabbitMQ message: {ex.Message}");
            }
        }
        [HttpGet("check-queue")]
        public IActionResult CheckQueue()
        {
            try
            {
                var result = _rbqm.CheckQueueStatus("expired-list-queue");
                return Ok(new
                {
                    Queue = "expired-list-queue",
                    MessageCount = result.MessageCount,
                    ConsumerCount = result.ConsumerCount
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"❌ Error checking queue: {ex.Message}");
            }
        }

    }
}
