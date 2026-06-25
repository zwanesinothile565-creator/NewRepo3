namespace CyberSecurityBotGUI
{
    public class Chatbot
    {
        public string GetResponse(string input)
        {
            input = input.ToLower();

            if (input.Contains("password"))
                return "Strong passwords should have at least 12 characters, including uppercase, lowercase, numbers, and symbols.";

            if (input.Contains("phishing"))
                return "Phishing is a cyberattack where attackers trick users into revealing sensitive information through fake emails, websites, or messages.";

            if (input.Contains("malware"))
                return "Malware is malicious software designed to damage, steal, or disrupt systems. Examples include viruses, worms, and ransomware.";

            if (input.Contains("ransomware"))
                return "Ransomware locks or encrypts your files and demands payment to restore access.";

            if (input.Contains("vpn"))
                return "A VPN encrypts your internet traffic and improves privacy when browsing online.";

            if (input.Contains("firewall"))
                return "A firewall monitors and controls incoming and outgoing network traffic based on security rules.";

            if (input.Contains("social engineering"))
                return "Social engineering manipulates people into giving away confidential information.";

            if (input.Contains("2fa") || input.Contains("multi-factor"))
                return "Multi-factor authentication adds extra security by requiring additional verification beyond a password.";

            if (input.Contains("safe browsing"))
                return "Safe browsing includes checking website URLs, avoiding suspicious links, and using secure HTTPS websites.";

            if (input.Contains("privacy"))
                return "Online privacy means protecting personal information from unauthorized access or misuse.";

            return "Ask me about Passwords, Phishing, Malware, Ransomware, VPNs, Firewalls, Privacy, Safe Browsing, or 2FA.";
        }
    }
}