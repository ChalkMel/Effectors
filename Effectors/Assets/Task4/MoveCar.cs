using UnityEngine;

public class MoveCar : MonoBehaviour
{

    [SerializeField] private WheelJoint2D frontWheel;
    [SerializeField] private WheelJoint2D rearWheel;
    [SerializeField] private float motorSpeed = 500f;
    [SerializeField] private float maxMotorTorque = 1000f;

    private JointMotor2D frontMotor;
    private JointMotor2D rearMotor;
    private float currentSpeed = 0f;

    private void Start()
    {
        frontMotor = new JointMotor2D();
        rearMotor = new JointMotor2D();

        frontMotor.maxMotorTorque = maxMotorTorque;
        rearMotor.maxMotorTorque = maxMotorTorque;
    }

    private void Update()
    {
        float horizontalInput = Input.GetAxis("Horizontal");

        currentSpeed = -horizontalInput * motorSpeed;

        frontMotor.motorSpeed = currentSpeed;
        rearMotor.motorSpeed = currentSpeed;

        frontWheel.motor = frontMotor;
        rearWheel.motor = rearMotor;
    }
}
