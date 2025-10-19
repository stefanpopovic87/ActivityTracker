import "@typespec/http";
import "@typespec/openapi3";

@service
@route("/ping")
namespace ActivityTrackerService {
  interface PingApi {
    @get ping(): { message: string };
  }
}