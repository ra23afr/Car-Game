using UnityEngine;
public class RobotController : MonoBehaviour
{
// Components
public WheelCollider FLC, FRC, RLC, RRC;
public Transform FLT, FRT, RLT, RRT;
// Movement parameters
private float baseMotorForce = 250f;
private float currentMotorForce;
private float maxSpeed = 4f;
private float minSpeed = 2f;
private float currentSpeed;
private Rigidbody rb;
// Steering parameters
private float maxSteerAngle = 90f; // Increased for sharper turns
private float currentSteerAngle = 0f;
private float steeringSensitivity = 5f; // Increased sensitivity
// Detection parameters
private float sensorLength = 2.5f;
private float frontSensorLength = 6f;
private float sensorHeight = 0.2f;
private void Start()
{
rb = GetComponent<Rigidbody>();
currentMotorForce = baseMotorForce;
}
private void FixedUpdate()
{
if (rb != null)
{
currentSpeed = rb.velocity.magnitude;
DetectBordersAndTurn();
AdjustSpeed();
ApplyMotorForce();
UpdateWheels();
}
}
private void DetectBordersAndTurn()
{
Vector3 sensorStartPos = transform.position + Vector3.up * sensorHeight;
RaycastHit[] hits;
// Forward sensors for early turn detection
hits = Physics.RaycastAll(sensorStartPos, Quaternion.Euler(0, -10, 0) *
transform.forward, frontSensorLength);
bool hitFrontLeft = IsHitNotCheckpoint(hits);
hits = Physics.RaycastAll(sensorStartPos, Quaternion.Euler(0, 10, 0) *
transform.forward, frontSensorLength);
bool hitFrontRight = IsHitNotCheckpoint(hits);
// Side sensors to detect track borders
hits = Physics.RaycastAll(sensorStartPos, -transform.right,
sensorLength);
bool hitLeft = IsHitLayer(hits, "Edge");
hits = Physics.RaycastAll(sensorStartPos, transform.right,
sensorLength);
bool hitRight = IsHitLayer(hits, "Edge");
// Visualize rays
Debug.DrawRay(sensorStartPos, Quaternion.Euler(0, -10, 0) *
transform.forward * frontSensorLength,
hitFrontLeft ? Color.red : Color.green);
Debug.DrawRay(sensorStartPos, Quaternion.Euler(0, 10, 0) *
transform.forward * frontSensorLength,
hitFrontRight ? Color.red : Color.green);
Debug.DrawRay(sensorStartPos, -transform.right * sensorLength, hitLeft ?
Color.red : Color.blue);
Debug.DrawRay(sensorStartPos, transform.right * sensorLength, hitRight ?
Color.red : Color.blue);
float targetSteerAngle = 0f;
// Adjust steering to stay centered
if (hitLeft)
{
targetSteerAngle = -maxSteerAngle * 0.5f;
Debug.Log("Adjusting Left");
}
else if (hitRight)
{
targetSteerAngle = maxSteerAngle * 0.5f;
Debug.Log("Adjusting Right");
}
// Faster steering response
currentSteerAngle = Mathf.Lerp(currentSteerAngle, targetSteerAngle,
Time.fixedDeltaTime * steeringSensitivity);
ApplySteering(currentSteerAngle);
}
private bool IsHitLayer(RaycastHit[] hits, string layerName)
{
foreach (var hit in hits)
{
if (hit.collider.gameObject.layer ==
LayerMask.NameToLayer(layerName))
{
return true;
}
}
return false;
}
private bool IsHitNotCheckpoint(RaycastHit[] hits)
{
foreach (var hit in hits)
{
if (hit.collider.gameObject.tag != "Checkpoint")
{
return true;
}
}
return false;
}
private void ApplySteering(float steerAngle)
{
if (FLC != null) FLC.steerAngle = steerAngle;
if (FRC != null) FRC.steerAngle = steerAngle;
}
private void AdjustSpeed()
{
if (currentSpeed > maxSpeed)
{
currentMotorForce = Mathf.Lerp(currentMotorForce, 0,
Time.fixedDeltaTime * 2f);
}
else if (currentSpeed < minSpeed)
{
currentMotorForce = Mathf.Lerp(currentMotorForce, baseMotorForce *
1.5f, Time.fixedDeltaTime * 2f);
}
else
{
currentMotorForce = Mathf.Lerp(currentMotorForce, baseMotorForce,
Time.fixedDeltaTime);
}
}
private void ApplyMotorForce()
{
if (FLC != null) FLC.motorTorque = currentMotorForce;
if (FRC != null) FRC.motorTorque = currentMotorForce;
if (RLC != null) RLC.motorTorque = currentMotorForce;
if (RRC != null) RRC.motorTorque = currentMotorForce;
}
private void UpdateWheels()
{
if (FLC != null && FLT != null) UpdateWheelPose(FLC, FLT);
if (FRC != null && FRT != null) UpdateWheelPose(FRC, FRT);
if (RLC != null && RLT != null) UpdateWheelPose(RLC, RLT);
if (RRC != null && RRT != null) UpdateWheelPose(RRC, RRT);
}
private void UpdateWheelPose(WheelCollider collider, Transform
wheelTransform)
{
Vector3 pos;
Quaternion rot;
collider.GetWorldPose(out pos, out rot);
wheelTransform.position = pos;
wheelTransform.rotation = rot;
}
}
