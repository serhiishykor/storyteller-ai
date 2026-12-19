import ReactMarkdown, { type Components } from "react-markdown";
import remarkBreaks from "remark-breaks";
import remarkGfm from "remark-gfm";

const components: Components = {
  h1: ({ children }) => <h1 className="mb-4 mt-6 text-3xl font-bold text-gray-900 first:mt-0">{children}</h1>,
  h2: ({ children }) => <h2 className="mb-3 mt-6 text-2xl font-bold text-gray-900 first:mt-0">{children}</h2>,
  h3: ({ children }) => <h3 className="mb-2 mt-5 text-xl font-semibold text-gray-900 first:mt-0">{children}</h3>,
  p: ({ children }) => <p className="mb-4 leading-7 last:mb-0">{children}</p>,
  ul: ({ children }) => <ul className="mb-4 list-disc space-y-1 pl-6 last:mb-0">{children}</ul>,
  ol: ({ children }) => <ol className="mb-4 list-decimal space-y-1 pl-6 last:mb-0">{children}</ol>,
  blockquote: ({ children }) => <blockquote className="my-4 border-l-4 border-purple-200 pl-4 italic text-gray-600">{children}</blockquote>,
  a: ({ href, children }) => <a href={href} className="text-purple-700 underline underline-offset-2 hover:text-purple-900" rel="noreferrer">{children}</a>,
  hr: () => <hr className="my-6 border-gray-200" />,
  code: ({ children, className }) => className
    ? <code className="block overflow-x-auto rounded-lg bg-gray-100 p-3 font-mono text-sm">{children}</code>
    : <code className="rounded bg-purple-50 px-1 py-0.5 font-mono text-[0.9em] text-purple-900">{children}</code>,
};

type MarkdownContentProps = {
  children: string;
  className?: string;
};

export default function MarkdownContent({ children, className }: MarkdownContentProps) {
  return (
    <div className={className}>
      <ReactMarkdown remarkPlugins={[remarkGfm, remarkBreaks]} components={components}>
        {children}
      </ReactMarkdown>
    </div>
  );
}
