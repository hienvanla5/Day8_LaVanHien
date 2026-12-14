(function () {
    "use strict";

    async function postJson(url, payload) {
        const response = await fetch(url, {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(payload)
        });

        let data = null;
        try {
            data = await response.json();
        } catch {
            data = { success: false, error: `Lỗi phản hồi từ server (${response.status}).` };
        }

        if (!response.ok || !data.success) {
            throw new Error(data.error || `Yêu cầu thất bại (${response.status}).`);
        }

        return data;
    }

    function appendMessage(container, role, text, isError) {
        const wrapper = document.createElement("div");
        wrapper.className = `ai-msg ${role === "user" ? "ai-msg-user" : "ai-msg-bot"}`;

        const bubble = document.createElement("div");
        bubble.className = "ai-msg-bubble" + (isError ? " ai-msg-error" : "");
        bubble.textContent = text;

        wrapper.appendChild(bubble);
        container.appendChild(wrapper);
        container.scrollTop = container.scrollHeight;
        return wrapper;
    }

    function bindChatInstance(config) {
        const form = document.getElementById(config.formId);
        const input = document.getElementById(config.inputId);
        const sendBtn = document.getElementById(config.sendBtnId);
        const messagesEl = document.getElementById(config.messagesId);
        const clearBtn = config.clearBtnId ? document.getElementById(config.clearBtnId) : null;

        if (!form || !input || !sendBtn || !messagesEl) {
            return;
        }

        const history = [];

        async function sendMessage(text) {
            const trimmed = text.trim();
            if (!trimmed) {
                return;
            }

            appendMessage(messagesEl, "user", trimmed, false);
            input.value = "";
            input.disabled = true;
            sendBtn.disabled = true;

            const typingEl = appendMessage(messagesEl, "bot", "Đang suy nghĩ...", false);
            typingEl.classList.add("ai-msg-typing");

            try {
                const data = await postJson("/Ai/Chat", {
                    message: trimmed,
                    history: history.slice(-10)
                });

                typingEl.remove();
                appendMessage(messagesEl, "bot", data.content, false);

                history.push({ role: "user", content: trimmed });
                history.push({ role: "assistant", content: data.content });
            } catch (err) {
                typingEl.remove();
                appendMessage(messagesEl, "bot", err.message, true);
            } finally {
                input.disabled = false;
                sendBtn.disabled = false;
                input.focus();
            }
        }

        form.addEventListener("submit", function (e) {
            e.preventDefault();
            sendMessage(input.value);
        });

        if (clearBtn) {
            clearBtn.addEventListener("click", function () {
                history.length = 0;
                messagesEl.innerHTML = "";
                appendMessage(
                    messagesEl,
                    "bot",
                    "Đã xóa lịch sử trò chuyện. Bạn cần tôi hỗ trợ gì tiếp theo?",
                    false
                );
            });
        }

        if (config.quickPromptSelector) {
            document.querySelectorAll(config.quickPromptSelector).forEach(function (btn) {
                btn.addEventListener("click", function () {
                    const prompt = btn.getAttribute("data-prompt");
                    if (prompt) {
                        sendMessage(prompt);
                    }
                });
            });
        }
    }

    function bindAiPageDescriptionGenerator() {
        const form = document.getElementById("descSuggestForm");
        if (!form) {
            return;
        }

        const presetSelect = document.getElementById("descProductPreset");
        const nameInput = document.getElementById("descProductName");
        const categorySelect = document.getElementById("descCategoryId");
        const priceInput = document.getElementById("descProductPrice");
        const keywordsInput = document.getElementById("descKeywords");
        const generateBtn = document.getElementById("descGenerateBtn");
        const outputEl = document.getElementById("descResultOutput");
        const copyBtn = document.getElementById("descCopyBtn");
        const errorBox = document.getElementById("descErrorBox");

        if (presetSelect) {
            presetSelect.addEventListener("change", function () {
                const selected = presetSelect.options[presetSelect.selectedIndex];
                if (!selected || !selected.value) {
                    return;
                }
                nameInput.value = selected.getAttribute("data-name") || "";
                priceInput.value = selected.getAttribute("data-price") || "";
                categorySelect.value = selected.getAttribute("data-category") || "";
            });
        }

        form.addEventListener("submit", async function (e) {
            e.preventDefault();
            errorBox.classList.add("d-none");
            errorBox.textContent = "";

            const productName = nameInput.value.trim();
            if (!productName) {
                errorBox.textContent = "Vui lòng nhập tên sản phẩm.";
                errorBox.classList.remove("d-none");
                return;
            }

            const selectedCat = categorySelect.options[categorySelect.selectedIndex];
            const categoryId = categorySelect.value ? parseInt(categorySelect.value, 10) : null;
            const categoryName = categorySelect.value && selectedCat ? selectedCat.textContent.trim() : null;
            const priceValue = priceInput.value ? parseFloat(priceInput.value) : null;

            const originalBtnText = generateBtn.textContent;
            generateBtn.disabled = true;
            generateBtn.textContent = "Đang tạo mô tả...";

            try {
                const data = await postJson("/Ai/SuggestDescription", {
                    productName: productName,
                    productPrice: Number.isNaN(priceValue) ? null : priceValue,
                    categoryId: Number.isNaN(categoryId) ? null : categoryId,
                    categoryName: categoryName,
                    keywords: keywordsInput.value.trim() || null
                });

                outputEl.value = data.content || "";
                if (copyBtn) {
                    copyBtn.classList.remove("d-none");
                }
            } catch (err) {
                errorBox.textContent = err.message;
                errorBox.classList.remove("d-none");
            } finally {
                generateBtn.disabled = false;
                generateBtn.textContent = originalBtnText;
            }
        });

        if (copyBtn) {
            copyBtn.addEventListener("click", async function () {
                if (!outputEl.value) {
                    return;
                }
                try {
                    await navigator.clipboard.writeText(outputEl.value);
                    const prev = copyBtn.textContent;
                    copyBtn.textContent = "Đã sao chép!";
                    setTimeout(function () {
                        copyBtn.textContent = prev;
                    }, 1500);
                } catch {
                    outputEl.select();
                }
            });
        }
    }

    function bindProductFormSuggestion() {
        const btn = document.getElementById("btnAiSuggestDescription");
        if (!btn) {
            return;
        }

        const nameInput = document.getElementById("ProductName");
        const priceInput = document.getElementById("ProductPrice");
        const categorySelect = document.getElementById("CategoryId");
        const descInput = document.getElementById("Description");
        const statusEl = document.getElementById("aiSuggestStatus");

        btn.addEventListener("click", async function () {
            if (statusEl) {
                statusEl.textContent = "";
                statusEl.className = "form-text";
            }

            const productName = nameInput ? nameInput.value.trim() : "";
            if (!productName) {
                if (statusEl) {
                    statusEl.textContent = "Vui lòng nhập ProductName trước khi gọi AI gợi ý.";
                    statusEl.className = "form-text text-danger";
                }
                if (nameInput) {
                    nameInput.focus();
                }
                return;
            }

            const priceVal = priceInput && priceInput.value ? parseFloat(priceInput.value) : null;
            let categoryId = null;
            let categoryName = null;
            if (categorySelect && categorySelect.value) {
                const parsedId = parseInt(categorySelect.value, 10);
                if (!Number.isNaN(parsedId)) {
                    categoryId = parsedId;
                    const opt = categorySelect.options[categorySelect.selectedIndex];
                    categoryName = opt ? opt.textContent.trim() : null;
                }
            }

            const originalText = btn.textContent;
            btn.disabled = true;
            btn.textContent = "Đang gợi ý...";

            try {
                const data = await postJson("/Ai/SuggestDescription", {
                    productName: productName,
                    productPrice: Number.isNaN(priceVal) ? null : priceVal,
                    categoryId: categoryId,
                    categoryName: categoryName
                });

                if (descInput) {
                    descInput.value = data.content || "";
                }
                if (statusEl) {
                    statusEl.textContent = "Đã gợi ý mô tả bằng AI (" + (data.model || "deepseek") + ").";
                    statusEl.className = "form-text text-success";
                }
            } catch (err) {
                if (statusEl) {
                    statusEl.textContent = err.message;
                    statusEl.className = "form-text text-danger";
                }
            } finally {
                btn.disabled = false;
                btn.textContent = originalText;
            }
        });
    }

    function bindFloatingWidget() {
        const toggleBtn = document.getElementById("aiWidgetToggleBtn");
        const closeBtn = document.getElementById("aiWidgetCloseBtn");
        const panel = document.getElementById("aiWidgetPanel");
        const input = document.getElementById("widgetChatInput");

        if (!toggleBtn || !panel) {
            return;
        }

        function setOpen(open) {
            panel.classList.toggle("d-none", !open);
            toggleBtn.classList.toggle("d-none", open);
            if (open && input) {
                input.focus();
            }
        }

        toggleBtn.addEventListener("click", function () {
            setOpen(true);
        });

        if (closeBtn) {
            closeBtn.addEventListener("click", function () {
                setOpen(false);
            });
        }
    }

    document.addEventListener("DOMContentLoaded", function () {
        bindChatInstance({
            formId: "pageChatForm",
            inputId: "pageChatInput",
            sendBtnId: "pageChatSendBtn",
            messagesId: "pageChatMessages",
            clearBtnId: "pageChatClearBtn",
            quickPromptSelector: ".ai-quick-prompt"
        });

        bindChatInstance({
            formId: "widgetChatForm",
            inputId: "widgetChatInput",
            sendBtnId: "widgetChatSendBtn",
            messagesId: "widgetChatMessages"
        });

        bindAiPageDescriptionGenerator();
        bindProductFormSuggestion();
        bindFloatingWidget();
    });
})();
