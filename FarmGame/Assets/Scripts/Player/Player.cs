using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    private Rigidbody2D rb;

    public float speed;
    private float inputX;
    private float inputY;
    //移动方向的整合
    private Vector2 movementInput;

    //获取身体上各个部位的animator
    private Animator[] animators;
    private bool isMoving;
    private bool inputDisable;

    //动画使用工具
    private float mouseX;
    private float mouseY;
    private bool useTool;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animators = GetComponentsInChildren<Animator>();
    }

    void OnEnable()
    {
        EventHandler.BeforeSceneUnloadEvent += OnBeforeSceneUnloadEvent;
        EventHandler.AfterSceneLoadedEvent += OnAfterSceneLoadedEvent;
        EventHandler.MoveToPosition += OnMoveToPosition;
        EventHandler.MouseClickEvent += OnMouseClickEvent;
    }

    void OnDisable()
    {
        EventHandler.BeforeSceneUnloadEvent -= OnBeforeSceneUnloadEvent;
        EventHandler.AfterSceneLoadedEvent -= OnAfterSceneLoadedEvent;
        EventHandler.MoveToPosition -= OnMoveToPosition;
        EventHandler.MouseClickEvent -= OnMouseClickEvent;
    }

    private void OnMoveToPosition(Vector3 targetPosition)
    {
        transform.position = targetPosition;
    }

    private void OnMouseClickEvent(Vector3 mouseWorldPos, ItemDetails itemDetails)
    {
        //没有选中物品时直接忽略，避免 itemDetails.itemType 空引用
        if (itemDetails == null) return;

        //TODO:执行动画
        if (itemDetails.itemType != ItemType.Seed && itemDetails.itemType != ItemType.Commodity && itemDetails.itemType != ItemType.Furniture)
        {
            mouseX = mouseWorldPos.x - transform.position.x;
            mouseY = mouseWorldPos.y - (transform.position.y + 0.85f);

            if (Mathf.Abs(mouseX) > Mathf.Abs(mouseY))
            {
                mouseY = 0;
            }
            else
            {
                mouseX = 0;
            }

            StartCoroutine(UseToolRoutine(mouseWorldPos, itemDetails));
        }
        else
        {
            EventHandler.CallExecuteActionAfterAnimation(mouseWorldPos, itemDetails);
        }
    }

    private IEnumerator UseToolRoutine(Vector3 mouseWorldPos, ItemDetails itemDetails)
    {
        useTool = true;
        inputDisable = true;
        try
        {
            yield return null;
            foreach (var anim in animators)
            {
                anim.SetTrigger("useTool");
                //人物的面朝向
                anim.SetFloat("InputX", mouseX);
                anim.SetFloat("InputY", mouseY);
                //Use Tool 混合树用的是 mouseX / mouseY，这里同步设置，避免朝向取到旧值
                anim.SetFloat("mouseX", mouseX);
                anim.SetFloat("mouseY", mouseY);
            }
            yield return new WaitForSeconds(0.45f);
            EventHandler.CallExecuteActionAfterAnimation(mouseWorldPos, itemDetails);
            yield return new WaitForSeconds(0.25f);
        }
        finally
        {
            //不管动作逻辑是否抛异常，都必须恢复状态，否则 inputDisable 会永久为 true，人物再也动不了
            useTool = false;
            inputDisable = false;
        }
    }

    private void OnAfterSceneLoadedEvent()
    {
        inputDisable = false;
    }

    private void OnBeforeSceneUnloadEvent()
    {
        inputDisable = true;
    }

    void Update()
    {
        if (!inputDisable)
        {
            PlayerInput();
        }
        else
        {
            isMoving = false;
        }
        SwitchAnimation();
    }

    void FixedUpdate()
    {
        if (!inputDisable)
            Movement();
    }

    private void PlayerInput()
    {
        //将键盘输入的上下左右值赋值给inputX,inputY
        //移动限制,只能上下左右横向移动,限制斜方向移动
        // if (inputY == 0)
        // {
        //     inputX = Input.GetAxisRaw("Horizontal");
        // }
        // if (inputX == 0)
        // {
        //     inputY = Input.GetAxisRaw("Vertical");
        // }


        inputX = Input.GetAxisRaw("Horizontal");
        inputY = Input.GetAxisRaw("Vertical");
        //如果走的是斜方向要限制速度,不然表现的效果就是斜方向走比横向快
        if (inputX != 0 && inputY != 0)
        {
            inputX = inputX * 0.6f;
            inputY = inputY * 0.6f;
        }

        //按下Shift后进行走路
        if (Input.GetKey(KeyCode.LeftShift))
        {
            inputX = inputX * 0.5f;
            inputY = inputY * 0.5f;
        }

        movementInput = new Vector2(inputX, inputY);
        isMoving = movementInput != Vector2.zero;
    }

    private void Movement()
    {
        //刚体移动
        rb.MovePosition(rb.position + movementInput * speed * Time.deltaTime);
    }

    private void SwitchAnimation()
    {
        foreach (var anim in animators)
        {
            anim.SetBool("isMoving", isMoving);
            anim.SetFloat("mouseX", mouseX);
            anim.SetFloat("mouseY", mouseY);
            if (isMoving)
            {
                anim.SetFloat("InputX", inputX);
                anim.SetFloat("InputY", inputY);
            }
        }
    }

}
