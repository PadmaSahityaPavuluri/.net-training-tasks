
export abstract class User {
    public userId: number;
    public name: string;
    public email: string;

    protected userType: string;

    constructor(
        userId: number,
        name: string,
        email: string
    ) {
        this.userId = userId;
        this.name = name;
        this.email = email;
        this.userType = "User";
    }

    login(): void {
        console.log(`${this.name} logged in successfully.`);
    }

    abstract displayRole(): void;
}
