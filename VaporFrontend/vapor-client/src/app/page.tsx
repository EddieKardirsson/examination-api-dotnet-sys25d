import { styleVariables } from "@/styles";

const { outerDivContainerStyle, mainContainerStyle } = styleVariables;

export default function Home() {
  return (
    <div className={outerDivContainerStyle}>
      <main className={mainContainerStyle}>
        <h1 className="text-8xl font-bold text-zinc-300">Vapor</h1>
        <p className="text-2xl text-zinc-400">Welcome to Vapor, the massive game library!</p>
      </main>
    </div>
  );
}
