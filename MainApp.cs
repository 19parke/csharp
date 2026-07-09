// using : C#의 키워드 중 하나
// C# 키워드 : C# 언어의 규격에 미리 정의되어 있는 특별한 단어 
// System : C# 코드가 기본적으로 필요로 하는 클래스를 담고 있는 [ 네임스페이스 ]
// using System : System 네임스페이스 안에 있는 클래스를 사용하겠다고 선언하는 것
// System.Console.WriteLine > Console.WriteLine 으로 줄여준다. 
using System;


// Console.WriteLine > WriteLine 으로 줄여준다. 
// using static : 어떤 데이터 형식의 (클래스, 구조체 , 인터페이스) 정적 멤버를 데이터 형식의 이름을 명시하지 않고 참조하겠다고 선언하는 것
// System.Console 이 이러한 정적 멤버를 여럿 가지고 있다 = System.Console은 클래스, 구조체와 같은 이런 정적 멤버를 여럿 가지고 있다. 
// Write(), WriteLine(), Read(), ReadLine() 메소드가 Console 클래스의 정적 멤버이다. 
// 그래서 결론적으로 > 
using static System.Console;

// namespace : 성격이나 하는일이 비슷한 클래스, 구조체, 인터페이스, 열거형 등을 하나의 이름 아래 묶는 일 
// System.IO namespace : 파일의 입출력 IO 을 다루는 각종 클래스 , 구조체, 열거 형식들이 있음 
// System.Priting namespace : 인쇄에 관련된 일을 하는 클래스들이 소속 
// 용도 : 10000개가 넘는 클래스들 > 개발자 사용 용이하게 > 용도별/분야별 정리되어 있는 namespace 
// 다른 namespace 에서 여기에 있는 클래스를 사용하고 싶을 때 : using Hello; 문장 이용하여 Hello namespace 참조
// ex) Hello.MainApp : 클래스가 소속되어 있는 namespace 이름 + . + 클래스 이름 
namespace Hello
{
    // Hello namespace 에 소속되어 있는 클래스 
    class MainApp
        // 클래스 : C# 프로그램을 구성하는 기본 단위, [데이터] + [데이터를 처리하는 기능 = 메소드] 구성 
        // 하나 이상 , 수백 수천개의 클래스 구성 가능
    {
        // 프로그램 실행이 시작되는 곳
        // MainApp이라는 클래스 안에 Main 이라는 메소드 , 데이터를 담는 코드는 없음 
        // [한정자] [반환형식] [메소드 이름] [매개변수] 

        // [ 한정자 ] : 메소드나 변수 등을 수식, public, protected 등
        // C# 프로그램의 각 요소는 코드가 실행되는 시점에 메모리에 올라감
        // static : 프로그램 처음 구동 시 진작에 메모리 할당 

        // [ 반환형식 ] : void 같은 경우 = 비어 있는 , 어떤 결과도 돌려주지 않을 것 

        // [ 매개 변수 ] : 메소드가 실행될 때 외부에서 전달되는 값 , Main 메소드의 경우 string[] args = 문자열 배열 args 라는 매개변수
        // > Hello.exe C#
        // [C#] : args, args[0] 인 C# 을 프롬프트에 출력
        static void Main(string[] args)
        {

            // 프로그램의 진입점 , 프로그램을 시작하면 실행 , 이 메소드가 종료되면 프로그램도 종료 
            // 모든 프로그램은 반드시 Main 이름을 가진 메소드를 가지고 있어야 한다.

            //SayHello();
            Greeter greeter = new Greeter();
            greeter.Greet();

            // 메소드 : 입력을 받아 계산 후 > 출력 
            //if (args.Length == 0)
            //{
            //    Console.WriteLine("사용법 : Hello.exe <이름>");
            //    // 메소드의 호출자, 메소드를 부른 쪽에 메소드의 실행결과 돌려주는 역할
            //    return;
            //    // 여기서는 Main 메소드를 종료하는 역할 
            //}

            //WriteLine("Hello, {0}!", args[0]);
        }

        // static 을 넣어줘야 하는 이유 : static 메소드는 프로그램 시작 시 메모리에 바로 올라가지만
        // static이 없는 메소드는 = 인스턴스 메소드 : 객체 (인스턴스)를 만들어야만 호출할 수 있음
        public static void SayHello()
        {
            Console.WriteLine("여러분, 안녕하세요?");
            Console.WriteLine("반갑습니다!");
        }
    }
}

// C# 애플리케이션 , C++ 애플리케이션
// ------------------------------
// .NET 라이브러리 
// ------------------------------
// Common Language Runtime (CLR) : C# 프로그램이 실행되는 환경, C# 프로그램이 실행되기 위해서는 CLR이 필요
// ------------------------------
// 운영체제 (Windows, Linux, MacOS...)
// ------------------------------
// 하드웨어 (x86/x64, ARM...)