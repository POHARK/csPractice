using System;
using System.Collections.Generic;
using System.Text;

namespace CSProject2
{
	internal class PrintScreen
	{
		//문장 한줄일지도? 몰?루
		//저장하는 공간!을 만드는 방법!
		//뭘 저장하려고 하는지? 무슨 이름으로 부를 것인지
		// 자료의 형태 => 자료형
		static string? 이름;
		static string? 클래스;
        static int index = 0;

        static int 마스터 = 70;
        static int 배경음 = 70;
        static int 효과음 = 70;

		static MainScreenDrawingFunction 본문그리기		=  ShowTitle;  
		static OptionDrawingFunction     선택지그리기		=  나는타이틀메뉴를그려주는것을해버려; 
		static InputFunction             입력받기		=  타이틀입력;  

		static void 타이틀화면으로()
		{
            본문그리기	= ShowTitle;
            선택지그리기 = 나는타이틀메뉴를그려주는것을해버려;
            입력받기		= 타이틀입력;
        }

		static void 환경설정화면으로()
		{
            본문그리기	= ShowOption;
            선택지그리기 = OptionMenu;
            입력받기		= OptionInput;
        }

		static void 사운즈화면으로()
		{
            본문그리기      = ShowSounds;
            선택지그리기    = SoundsMenu;
            입력받기        = SoundsInput;
        }

        //스타크래프트 시즈탱크
        //시즈모드를 하고 난 뒤에 기능이 바뀜
        //공격 / 이동 등 차이가 큼
        //기능을 자유롭게 바꿀 수 있음
        //홀드 => 공격
        //공격이라는 기능(함수) => Function
        //어떤 매개변수가 들어갈 수 있을까?
        //공격명령(대상)
        //위치사수명령() => 위 둘은 "모양"이 다르다! => 두개를 전환? 바꾸기가 애매함
        //함수라는 것은 반환값과 매개변수를 가지고 "모양"을 생각해볼 수 있는데
        //이 "모양"만 똑같으면 바꾸는 건 가능하다!
        //공격의 모양 : 공격명령(대상)
        //시즈탱크.공격 = 퉁퉁포;
        //시즈탱크.공격(드라군) => 퉁퉁포로 공격!
        //시즈탱크.공격 = 시즈모드;
        //시즈탱크.공격(드라군) => 시즈모드로 공격!
        //컴퓨터한테 함수의 "모양"을 미리 알려줄 수 있구나!

        //제 롤 실력 = 아이언
        //제 기능은 아이언 유저인 거죠!
        //제 계정이 있습니다. 제 계정이 아이언인가?
        //탑재된 기능을 좀.. 교체할 수 는 없을까요?
        //제 계정이 다이아였으면 좋겠음
        //계정에다가 다른 기능을 탑재 시키는 것 => "대리"
        //대리를 뛴다 => 대리자 => delegate => 델리게이트
        //함수는 어떻게 만들었는지
        //void 를 많이 씀 <= 이 위치는 반환값을 넣는 공간이었음
        //반환값 이름(매개변수)
        delegate void MainScreenDrawingFunction();
		delegate void OptionDrawingFunction(ref int select);
		delegate void InputFunction(조작키 입력된키, ref int select);
		//입력을 받는 함수는 이렇게 생겼을 거임!


        //render = 그리기
        //텍스쳐		: 그림 파일
        //스프라이트 : 게임에 넣을 수 있도록 정제된 이미지
        //sprite renderer : 그림을 그리기
        //mesh renderer   : 3D를 그리기
        public static void Render()
		{
			
			본문그리기();								// 본문을 그리는 방법!
            선택지그리기(ref index);                     // 메뉴를 그리는 방법!
		}

		public static void Input(조작키 입력된키)
		{
			입력받기(입력된키, ref index);               // 입력을 받는 방법!
		}

		//프로그래밍에서 이름을 지을 때에
		//띄어쓰기가 안되니까 대신 => _를 쓰거나 
		//스페이스로 띄어쓰기를 하는 게 아니라 => Shift로 띄어쓰기를 한다!
		//캐릭터생성
		//캐릭터쌩성? 대문자가 안돼..
		//캐릭터_생성
		//마우스를 올리면 진명이 나옴 => 얘를 사용하려면 진명이 있어야 함!
		//public  : 공공의   << 누구든지 나에게 부탁할 수 있다!
		//private : 개인적인 << 남이 나한테 감히 명령으로 할 수 없는 것
		//			모든 기능에 기본 탑재!
		public static void ShowTitle()
		{
			//int a = 3;
			//int b = 3;
			// b++;
			// 이때 b의 값은? 4
			// 이때 a의 값은? 3
			// 이 친구가 복제되지 않게 참조만 하고싶다
			//                       Referance
			// 원본을 그대로 가져가! => 이 안쪽에서 select를 바꾸면 원본도 바뀐다!
			

			//int select = 0;
   //         타이틀입력(ref select);

            

			
   //         이름 = 정보입력("당신의 이름은");			
			//클래스 = 정보입력("당신의 클래스는");
			//Console.WriteLine("아아, 좋네요. [위대한" + 클래스 + 이름 + "]라고 부르면 될까요?");
			
			//Background : 배경
			//배경 색깔!
			//Foreground : 앞면 => 글자
			//콘솔의        앞면색상은 콘솔색상에
			//Console => 제어판
			//Write => 글을 적다
			//Line => 한 줄
			//제어판에 글을 한 줄 적다
			//		의
			//		.
			//몬스터.공격(대상) 몬스터의 공격!
			녹색();
			Console.WriteLine("==============================");
			노랑();
			//한 줄 : Line => 없애보기!
			Console.Write("         MY ");
			빨강();
			Console.Write("FIRST ");
			파랑();
			Console.WriteLine("GAME        ");
			녹색();
			Console.WriteLine("==============================");
			색깔초기화();

        }

		static void ShowOption()
		{
            녹색();
            Console.WriteLine("[Option]");
            Console.WriteLine("==============================");
        }

		static void OptionMenu(ref int select)
		{
            반짝한줄("[GamePlays]",		select, 0);
            반짝한줄("[Inputs]",			select, 1);
            반짝한줄("[Graphics]",		select, 2);
            반짝한줄("[Sounds]",			select, 3);
            반짝한줄("[Miscellaneous]",	select, 4);
            녹색();
            Console.WriteLine("----------------------");
			색깔초기화();
            반짝한줄("[Exit]",			select, 5);
        }

        static void OptionInput(조작키 입력된키, ref int select)
        {
            bool 계속해야하는거니;
            계속해야하는거니 = 방향키(입력된키, ref select, 5);

            if (!계속해야하는거니) //확인을 눌렀다면
			{
                switch (select)
                {
                    case 0:
                        break;
                    case 1:                        
                        break;
                    case 2:
                        break;
                    case 3:
                        select = 0;
                        사운즈화면으로();
                        break;
                    case 4:
                        
                        break;
                    case 5:
						select = 1;
						타이틀화면으로();
                        break;
                    default:
                        break;
                }
            }

		}

		static void ShowSounds()
		{            
            녹색();
            Console.WriteLine("[Option] -> ");
            노랑();
            Console.WriteLine("[Sounds]");
            Console.WriteLine("==============================");
            색깔초기화();
        }

        static void SoundsMenu(ref int select)
        {
            파랑();
            Console.WriteLine("[Volume]");           
            반짝한줄($"MASTER:<   {마스터}   >%", select, 0);
            반짝한줄($"BGM   :<   {배경음}   >%", select, 1);
            반짝한줄($"SFX   :<   {효과음}   >%", select, 2);
            빨강();
            Console.WriteLine("-----------------------------");
            파랑();            
            Console.WriteLine("[Announce]");            
            반짝한줄("Type  :",  select, 3);
            반짝한줄("[]", select, 4);
            반짝한줄("[]", select, 5);
            반짝한줄("[]", select, 6);
            빨강();
            Console.WriteLine("-----------------------------");
            색깔초기화();
            반짝한줄("[Exit]", select, 7);
        }


        static void SoundsInput(조작키 입력된키, ref int select)
        {
            switch (입력된키)
            {
                case 조작키.좌:
                    switch (select)
                    {
                        case 0: 마스터--; break;
                        case 1: 배경음--; break; 
                        case 2: 효과음--; break; 
                    }
                    break;
                case 조작키.우:
                    switch (select)
                    {
                        case 0: 마스터++; break;
                        case 1: 배경음++; break;
                        case 2: 효과음++; break;
                    }
                    break;
            }
            if (!방향키(입력된키, ref select, 7)) //확인을 눌렀다면
            {
                //switch (value) => value에 따라 "기능"을 다르게 사용 [케이스를 나누고 각각 브레이크 필요, 값 표출 시 리턴도 사용해야함]
                //(value) switch => value에 따라 "값"을 다르게 표시
                switch (select)
                {
                    case 0:
                        break;
                    case 1:
                        break;
                    case 2:
                        break;
                    case 3:
                        break;
                    case 4:
                        break;
                    case 5:
                        break;
                    case 6:
                        break;
                    case 7:
                        select = 3;
                        환경설정화면으로();
                        break;
                    default:
                        break;
                }
            }

        }

        

        static void 나는타이틀메뉴를그려주는것을해버려(ref int select)
        {
            //                 escape sequence (그냥 글자가 아님!)
            //                 \n = new line   (엔터)
            //                 \b = Backspace  (하나 지우기)
            //                 \t = Tab        (탭)
            //                 \a = Alert      (경고)
            //                 \" = " 입력, 프로그래밍에서 사용하는 기호를 글자로 쓰고 싶을 때
            //select가 0번이라면 시작하기에 불이 들어옴

            // if(조건) 내용
            // else          : if 말고 다른 거
            반짝한줄("[시작하기]", select, 0);
            반짝한줄("[환경설정]", select, 1);
            반짝한줄("[게임종료]", select, 2);

            //void    : 공허 
            //string? : 한줄이 있을지도?
			//확인 / 취소
			//방향키 입력이 계속 되어야 하는가? => 여부를 돌려줄 수 있도록
			//가능! => True / False => bool
			
            
        }

		//지금보여
		static void 타이틀입력(조작키 입력된키, ref int select)
		{
			bool 계속해야하는거니;
			
			계속해야하는거니 = 방향키(입력된키, ref select, 2);

			if (!계속해야하는거니)
			{
				switch (select)
				{
					case 0:
						break;
					case 1:
						select = 0;
						환경설정화면으로();
						break;
					case 2:
						break;                    
                    default:
						break;
				}
			}

		}

		static bool 방향키(조작키 입력된키, ref int select, int 최댓값)
        {

            //키보드에서는 뭐가 나오는지 어떻게 정해야 하고? 이걸 어떻게 저장할 것인지
            //입력된키 = 인풋키보드();
            //입력된 키에 의해서 다른 행동을 할 수 있는 방법!
            switch (입력된키)
            {
                //둘 중에 더 큰 거    =>최대값() Max()
                //1  2  = 2
                //7  2  = 7

                //둘 중에 더 작은 거  =>최소값() Min()
                //0  1  = 0
                //9999 9999 = 9999

                //숫자가 계속 내려간다고 했을 때!
                //Select가 영원히 내려간다고 생각해보자
                //Max(A,B)나 Min(A,B)을 가지고 0보다 밑으로 내려가지 않게 하는 방법이 있음!
                case 조작키.상:
                    select = Math.Max(select - 1, 0);
                    return true;

                case 조작키.하:
                    select = Math.Min(select + 1, 최댓값);
                    return true;

                case 조작키.확인:
                    return false;
                default:
                    return true;
            }
        }
        //자료형 : 어차피 컴퓨터 안에 있는 모든 것은 0과 1
        //         0과 1의 뭉치를 어떻게 읽을 건지 선택한다
        //         int long short bool byte float double string => 기본자료형!
        //         이것들 말고도 직접 만든 웬만한 모든 것들은 자료형으로 쓸 수 있음! (변수 제외)
        //         개념으로 만들어둔 enum class struct
        //		   내부 요소를 내가 설명해놓는 모든 것들은 -> 자료형으로 저장할 수 있음
        //         함수도 자료형으로 저장할 수 있음!

        //나열하다! enumerate
        //컴퓨터는 숫자로, 나는 글자로 본다
        //글자를 숫자에 매핑해놓은 것!
        public enum 조작키
		{
			//enum에서 부터 시작하니까 보통 마이너스를 신경쓰지 않음!
			//enum은 int 자료형이랑 똑같고, 범위도 같다!
			//가끔씩은 -1이 "문제 생김"이라고 표현하는 곳들도 많긴 함!
            _지정되지않은키 = -1,

            우, 우상, 상, 좌상, 좌, 좌하, 하, 우하,
			_방향키개수,

			_시스템키시작 = 1000, //enum은 숫자를 할당하는 거니까 우리가 직접 쓸 수 있음!
			취소, 확인,
            메뉴,
			_시스템키끝,
			_시스템키개수 = _시스템키끝 - _시스템키시작 - 1, //얘네들 전부 숫자니까 바로 계산도 가능함!
		}

		//키를 눌렀을 때에 모든 키를 다 쓸 수 있는 건 아님!
		//정해져있는 키 중에 하나를 누를 거잖슨
		//키를 받아서 구분해보기!

		 public static 조작키 인풋키보드()
		{
			ConsoleKeyInfo 입력한키;
			입력한키 = Console.ReadKey();
			//입력한 키안에 정보가 들어있어요!
			//입력한 키에 따라서 다른 행동을 할 수 있도록!
			//변경할 수 있도록 하기!
			//ex) 야구에서는 포지션이 있음!
			//타자 <-> 투수 => 왼손이냐 오른손이냐가 좀 중요함!
			//상황에 따라서 타석을 바꾸는 경우
			//스위치 히터라고 합니다!
			//switch
			//머리통(조건)
			//{
			//  몸통
			//}
			//상황 => Case

			조작키 결과;

			//키 => 어떤 기능에 해당하는지 연결했음!
			//A -> B 연결하는 것 자체를 뭐라고 부르는지 아심?
			//매핑
			//키 매핑
			//switch(입력키) => 입력키에 따라 다른 행동!
			//(입력키)switch => 입력키에 따라 다른 값!
			결과 = (입력한키.Key) switch
			{
				ConsoleKey.UpArrow or ConsoleKey.W      => 조작키.상,
				ConsoleKey.DownArrow or ConsoleKey.S    => 조작키.하,
				ConsoleKey.LeftArrow or ConsoleKey.A    => 조작키.좌,
				ConsoleKey.RightArrow or ConsoleKey.D   => 조작키.우,
				ConsoleKey.Enter or ConsoleKey.Spacebar => 조작키.확인,
				//break; 달리는 스위치는 멈추지 않아. 브레이크가 없으면 중괄호 끝까지 감.
				ConsoleKey.Escape                       => 조작키.메뉴,
				ConsoleKey.X                            => 조작키.취소,
				_                                       => 조작키._지정되지않은키
				//_(언더바)는 무시
			};
			return 결과;
		}

        //어떨 때는 이름, 어떨 때는 직업을 써야할 떄
        //변수
        //f(x)
        //정보입력(x)
        //                                 class에 넣었던 변수      : 멤버변수
        //                                 함수의 괄호에 넣었던 변수 : 매개변수
        //정보입력의 결과물은 내가 보내줄게!
        //밖에서 알아서 써! => 함수를 발동하고 나면 결과물의 종류를 알려주기!
        //입력된 문장을 결과물로 내줄 거임 => string
        //결과물로 "돌려준다
				       



        static string? 정보입력(string 질문내용)
		{
            노랑();
            //Apend = 글에 덧붙이다
            //Concatenate = 글을 연결하다
            //string.Concat(인포메이션, " : ") = 인포메이션 + " : "

            Console.Write(string.Concat(질문내용, " : "));
            입력창색깔();

			//정보입력을 통해서 어디로 정보를 내보내주는가? 라고 하는 걸 딱 정할 수가 없다!
			//결과물도 목적지가 "변할 수 있다"
			//목적지를 미리 적을 수 없다면 어떻게 해야할까?
			//몬스터 때리는 기능을 만든다면 => 특정 몬스터를 대상으로 제작할 수는 없음
			//ex) 2026년 12월 15일 3시 12분 28초에 마을 앞에 소환된 슬라임을 때리는 기능 만들래? ㄴㄴ
			//게임을 만들면서 -> 섭종하는 타이밍까지 알 수 있음? ㄴㄴ
			//잠깐동안 얘를 저장해놓을 공간이 필요함!!
			//         변수
			//변수는 기본적으로 {} <- 안에서만 살아갈 수 있다!
			string? 입력한내용;
			입력한내용 = Console.ReadLine();
            색깔초기화();
            //리턴을 하는 것 = 여기서 함수를 끝내겠다!
			//                답안을 입력하는 상황!
            return 입력한내용; // 리턴을 하는 타이밍 = 계산이 끝나서 이거 받아!
        }
		
		static void 색깔초기화()
		{
            Console.ResetColor();
        }

		//  함수 매개변수에서는 앞쪽에 자주 바꿀/중요한 거 => 뒤쪽에는 일반적으로 계속 똑같이 쓸 거
		//반짝한줄(숫자, 숫자, 글자)
		static void 반짝한줄(string sentence, int selectedNumber, int highlightNumber)
		{
			// 선택된 숫자와       빛나는 숫자가 동일하면 빛나게 만들기
            if (selectedNumber == highlightNumber) 선택색깔();
            else								   색깔초기화();
            Console.WriteLine(sentence);
            색깔초기화();
        }

        static void 입력창색깔()
		{
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;
        }

        static void 선택색깔()
		{
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.DarkCyan;
        }



        static void 녹색()
		{
			Console.ForegroundColor = ConsoleColor.DarkGreen;
		}
		static void 노랑()
		{
			Console.ForegroundColor = ConsoleColor.Yellow;
		}
		static void 빨강()
		{
			Console.ForegroundColor = ConsoleColor.DarkRed;
		}
		static void 파랑()
		{
			Console.ForegroundColor = ConsoleColor.Blue;
		}
	}
}
