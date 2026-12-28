#if TEST
using System;

namespace LaoWuCat
{
    partial class Checks
    {
        internal static void RequiredGameTests()
        {
            // Exercise the same lock used by a live desk without opening a
            // socket, a window, or the user's profile.
            for(int kind=0;kind<CardRules.Names.Length;kind++){
                string name=CardRules.Names[kind];
                bool pending=true;
                int saves=0;
                var state=new PetState{Nickname="橘子",Total=100000};
                using(var owner=new CardRoom(state,()=>saves++,true,kind,10,3){BlockNewRounds=()=>pending}){
                    Check(!owner.CanInvite&&!owner.CanStart&&!owner.Begin(),name+" mandatory update blocks lobby");
                    pending=false;
                    Check(owner.CanInvite&&owner.Begin()&&owner.Playing,name+" playable after withdrawal");
                    pending=true;
                    for(int i=0;owner.Playing&&i<300;i++){
                        if(owner.View.Turn==owner.Me)
                            Check(owner.Act(owner.TestGame.Bot(owner.Me)),name+" current turn remains playable");
                        else owner.TestStep();
                    }
                    Check(owner.View!=null&&owner.View.Over&&state.CardRounds==1&&
                        state.CardFees==owner.Fee&&saves==1,name+" settle exactly once before update");
                    Check(!owner.Begin()&&!owner.CanInvite&&saves==1,name+" no rematch while pending");
                    pending=false;
                    Check(owner.Begin()&&owner.Playing,name+" rematch after withdrawal");
                }
            }
        }
    }
}
#endif
