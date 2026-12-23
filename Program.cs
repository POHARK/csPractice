namespace CSProject2
{
	internal class Program
	{
        //메인		=> 기반이 되는 공간!
        //프로그램	=> 전자 계산기가 진행하는 함수 f(x) 묶음
        //									Function => 기능
        //									길찾기(목표) => 목표를 향한 길찾기!
        //									공격(누구) => 누구를 때리기!
        //									f()
        static void Main()
        {
            PrintScreen.조작키 input = PrintScreen.조작키._지정되지않은키;

            //1프레임 안에 계산을 하기도 함!!
            //FPS = Frame Per Seconds
            //Game Main Loop : 게임 메인 반복 구간

            //if    메뉴가 눌리지 않았다면
            //while 메뉴가 눌리지 않은 동안에!
            //while은 if랑 동일하게 사용하되, while이라고만 적으면 (조건 맞으면) 반복해주지만!
            //처음에 시작할 때에 딱 한 번 내용을 실행하고 그 다음에 조건을 판단하는 게 가능하다!
            do //일단 해
            {
                //그리기 전에 지우고!
                Console.Clear();
                //화면을 그린다!
                PrintScreen.Render();
                //입력을 한다!
                input = PrintScreen.인풋키보드();
                PrintScreen.Input(input);
            }
            while (input != PrintScreen.조작키.메뉴);
            {

            }


        }

        static void ReferenceType_ValueType()
        {
                
			float savedTime = 180f, initialTime = -5f;
			//timePassed는 "실제 값"이 들어가는 공간!
			float timePassed;
			timePassed = initialTime;

            //구조체는 "값 타입"입니다!
            //구조체에다가 다는 구조체를 대입(=)하는 경우에도
            //복사가 일어난다!
            //실제 값을 저장하는 용도!

            CCDuration ShieldCharge = new(){type = CrowdControl.Stun, time = 0.02f};
            CCDuration usingCC;
            usingCC = ShieldCharge;

            //Unit과 CCDurantion의 개념을 만들어 놓고 왔기 때문에!
            //복수 대상!
            //Class는 참조타입 => 몬스터를 바라봐야 한다거나 => 원본을 대상으로 하는 경우!
            //                   객체 단위의 무언가를 만들 때 사용한다!

            Unit sona = new(), teemo = new();
            Unit revengeTarget;
			revengeTarget = teemo;

			Console.WriteLine($"지난시간 : {timePassed}");
			Console.WriteLine($"군중제어 : {usingCC.time}");
			Console.WriteLine($"복수대상 : {revengeTarget.curHP}");

			timePassed += 15f;
            usingCC.time = 0.5f;
            revengeTarget.curHP = 1;


            //원본을 따져봤을 때에 => float는 원본이 훼손 x, Unit은 원본이 훼손
            //float는 =을 사용했을 때에 원본을 갖다 넣는 것이 아니라 원본에 있던 "값"을 가져다가 복사해온 것!
            //timePassed = initialTime; << 이 타이밍!
            //                             복사 한 번 하고 끝냈음!
            //timePassed = 10; 여기에 새로운 숫자를 넣는 것!
            //                 timePassed에다가 새로운 값을 또 복사해서 넣을 뿐
            //                 initialTime이 바뀌지가 않는다!

            //revengeTarget = teemo; << 이 타이밍!
            //                          복사 한번하고 끝냈음!
            //revengeTarget = sona;  << 여기에는 새로운 유닛을 넣는 것!
            //                          revengeTarget에다가 새로운 값을 복사해서 넣을 뿐
            //                          teemo가 sona로 바뀌진 않음

            // 둘 다 복사라는 건 알겠음. 그럼 뭘 복사해서 넣은 건가요?
            // float, double, int 등 => 기본 자료형 값타입 => 실제 대상의 값을 바로 저장함
            // class << 아까전에 복사해봤더니 원본도 같이 바뀌었음!
            //          복제가 일어나는 것 같진 않음!  => 그건 안 일어나는 것처럼 보일 뿐!
            //          대상을 복사를 하긴 해야하는데 복제를 하진 않는다.
            //          대상을 "찾는" 방법을 복사하는 방식!
            //       ex)택배 => 저는 한 달에 한 번씩 펩시 제로제로 220ml 박스를 시킴
            //			    => 택배 회사에 "제 집"을 알려줘야 함
            //              => 저도 제 집을 알아야하고, 택배회사도 제 집을 알아야 함!
            //              => 내 집을 복제해서 택배회사에 전달하기? <= 말도 안 됨.
            //              => 그럼 어떻게 배달을 받고 있는가?
            //              => 집을 주는 게 아니라, 내 집 주소를 준다!
            //              주소를 쓰는 경우 : 참조타입(값타입과 다름)
            //              사물을 하나 만들어놓고 그 주소만 기억해서 사용하기

            //class : 참조타입  => 주소로 대상을 찾는 것! => 0번 = 없는 것
            //                                            컴퓨터에서 "없을 수 있는 존재" => 참조타입

            //int 번호 = 0; << 번호가 없다는 뜻? 번호가 0일 수도 있잖아요.
            //                 0이라는 것과 없다라는 것은 같지 않으니까!

            //                                      몇 번째 칸? << 0번째
            //                                RAM => 셀 번호    << null
            //        Unit RevengeTarget; << 복수대상의 집주소   << 지금은 모름

            // Unit
            //            RevengeTarget = teemo; << 복수 대상은 티모
            //                                      주소  티모의 집주소
            //            RevengeTarget.curHP => 복수 대상의 현재 HP
            //                                    ㄴ주소로 가면 => 티모
            //값을 저장하느냐 주소를 저장하느냐
            //  값타입          참조타입

            //글면 주소가 있으려면 무슨 짓거리를 해야 하는가?+
            //     ㄴRAM에 이 대상의 위치
            //               ------
            //                처음부터 있는 걸까? => 그때그때 컴퓨터한테 만들어 달라고 해야 함
            //new를 사용하면 대상을 "생성"해서 "RAM에 올려줌" => 올렸음 ㅇㅇ => 주소를 알려줘요
            Console.WriteLine($"=======inspecting======");
            Console.WriteLine($"초기시간 : {timePassed}");
            Console.WriteLine($"방패밀기 : {ShieldCharge.time}");
            Console.WriteLine($"캡틴티모 : {teemo.curHP}");




        }
    }
}
