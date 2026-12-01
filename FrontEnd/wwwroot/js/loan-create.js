// @ts-check

/** @typedef {{id: number, firstName: string, lastName: string, username: string}} ReaderItem */
/** @typedef {{id: number, title: string, isbn?: string | null, publisher?: string | null, availableCopies: number}} BookItem */
/** @template T @typedef {{items: T[], hasMore: boolean}} SearchPage */

document.addEventListener('DOMContentLoaded', function () {
    /**
     * @template {HTMLElement} T
     * @param {string} id
     * @param {{new (...args: any[]): T}} elementType
     * @returns {T}
     */
    function requireElement(id, elementType) {
        const element = document.getElementById(id);
        if (!(element instanceof elementType)) {
            throw new Error(`Elemento del formulario no encontrado o de tipo incorrecto: ${id}`);
        }
        return element;
    }

    // ============================================
    // BUSCADOR DE LECTORES
    // ============================================

    const readerSearch = requireElement('readerSearch', HTMLInputElement);
    const picker = requireElement('readerPicker', HTMLElement);
    const dropdown = requireElement('readerDropdown', HTMLElement);
    const readers = requireElement('readersContainer', HTMLElement);
    const readerId = requireElement('selectedReaderId', HTMLInputElement);
    const readerSummary = requireElement('selectedReaderSummary', HTMLElement);
    const readerEmpty = requireElement('readerSearchEmpty', HTMLElement);
    const readerError = requireElement('readerSearchError', HTMLElement);
    const readerLoading = requireElement('readerLoading', HTMLElement);
    const readerPager = requireElement('readerPager', HTMLElement);
    const readerPrevious = requireElement('readerPrevious', HTMLButtonElement);
    const readerNext = requireElement('readerNext', HTMLButtonElement);
    const readerCount = requireElement('readerCount', HTMLElement);
    let readerPage = 0, readerQuery = '', requestId = 0;
    /** @type {number | undefined} */
    let readerTimer;
    /** @type {AbortController | undefined} */
    let request;

    function closeReaders() {
        window.clearTimeout(readerTimer);
        requestId++;
        request?.abort();
        dropdown.hidden = true;
        readerSearch.setAttribute('aria-expanded', 'false');
    }

    function prepareReaders() {
        window.clearTimeout(readerTimer);
        requestId++;
        request?.abort();
        dropdown.hidden = false;
        readerSearch.setAttribute('aria-expanded', 'true');
        dropdown.dataset.state = 'loading';
        readers.replaceChildren();
        readerEmpty.hidden = true;
        readerError.hidden = true;
        readerPager.hidden = true;
        readerLoading.hidden = false;
    }

    async function fetchReaders() {
        const current = ++requestId;
        request = new AbortController();
        try {
            const url = new URL(window.location.href);
            url.search = '';
            url.searchParams.set('handler', 'Readers');
            url.searchParams.set('q', readerQuery);
            url.searchParams.set('page', String(readerPage));
            const response = await fetch(url, { signal: request.signal });
            if (!response.ok) throw new Error('Error de busqueda');
            /** @type {SearchPage<ReaderItem>} */
            const result = await response.json();
            if (current !== requestId) return;
            const items = result.items || [];
            for (const item of items) {
                const name = `${item.firstName} ${item.lastName}`;
                const option = document.createElement('div');
                option.className = 'reader-option form-check px-4 py-2 border-bottom';
                const radio = document.createElement('input');
                radio.type = 'radio';
                radio.name = 'readerChoice';
                radio.className = 'form-check-input reader-radio';
                radio.id = `reader_${item.id}`;
                radio.value = String(item.id);
                radio.dataset.name = name;
                radio.checked = readerId.value === radio.value;
                const label = document.createElement('label');
                label.className = 'form-check-label w-100';
                label.htmlFor = radio.id;
                label.textContent = `${name} (${item.username})`;
                function selectReader() {
                    readerId.value = radio.value;
                    readerSummary.textContent = name;
                    readerSearch.value = name;
                    closeReaders();
                }
                radio.addEventListener('change', selectReader);
                radio.addEventListener('click', () => { if (radio.checked) selectReader(); });
                option.append(radio, label);
                readers.append(option);
            }
            readerEmpty.hidden = items.length !== 0;
            readerPager.hidden = items.length === 0 && readerPage === 0;
            readerPrevious.disabled = readerPage === 0;
            readerNext.disabled = !result.hasMore;
            readerCount.textContent = `Pagina ${readerPage + 1} · ${items.length} lectores`;
            dropdown.dataset.state = 'ready';
        } catch (error) {
            if (current !== requestId) return;
            readerError.hidden = false;
            dropdown.dataset.state = 'error';
        } finally {
            if (current === requestId) readerLoading.hidden = true;
        }
    }

    function openReaders() {
        if (!dropdown.hidden) return;
        readerQuery = readerId.value !== '0' ? '' : readerSearch.value.trim();
        readerPage = 0;
        prepareReaders();
        fetchReaders();
    }
    readerSearch.addEventListener('focus', openReaders);
    readerSearch.addEventListener('click', openReaders);
    readerSearch.addEventListener('input', () => {
        readerId.value = '0';
        readerSummary.textContent = 'Ninguno';
        readerQuery = readerSearch.value.trim();
        readerPage = 0;
        prepareReaders();
        readerTimer = window.setTimeout(fetchReaders, 300);
    });
    readerPrevious.addEventListener('click', () => {
        if (readerPage === 0) return;
        readerPage--; prepareReaders(); fetchReaders();
    });
    readerNext.addEventListener('click', () => {
        readerPage++; prepareReaders(); fetchReaders();
    });
    document.addEventListener('pointerdown', event => {
        if (event.target instanceof Node && !picker.contains(event.target)) closeReaders();
    });
    picker.addEventListener('keydown', event => {
        if (event.key === 'Escape') closeReaders();
    });
    picker.addEventListener('focusout', event => {
        if (event.relatedTarget instanceof Node && !picker.contains(event.relatedTarget)) closeReaders();
    });

    // ============================================
    // CATÁLOGO PAGINADO DE LIBROS Y SELECCIÓN PERSISTENTE
    // ============================================
    const bookSearch = requireElement('bookSearch', HTMLInputElement);
    const bookPicker = requireElement('bookPicker', HTMLElement);
    const bookDropdown = requireElement('bookDropdown', HTMLElement);
    const booksContainer = requireElement('booksContainer', HTMLElement);
    const bookEmpty = requireElement('bookSearchEmpty', HTMLElement);
    const bookError = requireElement('bookSearchError', HTMLElement);
    const bookLoading = requireElement('bookLoading', HTMLElement);
    const bookPager = requireElement('bookPager', HTMLElement);
    const bookPrevious = requireElement('bookPrevious', HTMLButtonElement);
    const bookNext = requireElement('bookNext', HTMLButtonElement);
    const bookCount = requireElement('bookCount', HTMLElement);
    const selectedBookInputs = requireElement('selectedBookInputs', HTMLElement);
    const selectedBooksCount = requireElement('selectedBooksCount', HTMLElement);
    const selectedBooksSummary = requireElement('selectedBooksSummary', HTMLElement);
    const bookLimitError = requireElement('bookLimitError', HTMLElement);
    /** @type {Map<string, string>} */
    const selectedBooks = new Map();
    for (const input of selectedBookInputs.querySelectorAll('input')) {
        selectedBooks.set(input.value, input.dataset.title ?? `Libro #${input.value}`);
    }
    let bookPage = 0, bookQuery = '', bookRequestId = 0;
    /** @type {number | undefined} */
    let bookTimer;
    /** @type {AbortController | undefined} */
    let bookRequest;

    function renderSelectedBooks() {
        selectedBookInputs.replaceChildren();
        selectedBooksSummary.replaceChildren();
        for (const [id, title] of selectedBooks) {
            const input = document.createElement('input');
            input.type = 'hidden';
            input.name = 'SelectedBookIds';
            input.value = id;
            input.dataset.title = title;
            selectedBookInputs.append(input);
            const chip = document.createElement('span');
            chip.className = 'badge bg-light text-dark border d-inline-flex align-items-center gap-2 text-wrap text-start';
            const text = document.createElement('span');
            text.textContent = title;
            const remove = document.createElement('button');
            remove.type = 'button';
            remove.className = 'btn-close';
            remove.style.fontSize = '0.65rem';
            remove.setAttribute('aria-label', `Quitar ${title}`);
            remove.addEventListener('click', () => {
                selectedBooks.delete(id);
                renderSelectedBooks();
            });
            chip.append(text, remove);
            selectedBooksSummary.append(chip);
        }
        const count = selectedBooks.size;
        selectedBooksCount.textContent = count + (count === 1 ? ' libro seleccionado' : ' libros seleccionados');
        bookLimitError.style.display = count > 2 ? 'block' : 'none';
        if (count === 0) selectedBooksSummary.textContent = 'Ninguno';
        for (const cb of booksContainer.querySelectorAll('.book-checkbox')) {
            if (cb instanceof HTMLInputElement) cb.checked = selectedBooks.has(cb.value);
        }
    }

    function closeBooks() {
        window.clearTimeout(bookTimer);
        bookRequestId++;
        bookRequest?.abort();
        bookDropdown.hidden = true;
        bookSearch.setAttribute('aria-expanded', 'false');
    }

    function prepareBooks() {
        window.clearTimeout(bookTimer);
        bookRequestId++;
        bookRequest?.abort();
        bookDropdown.hidden = false;
        bookSearch.setAttribute('aria-expanded', 'true');
        bookDropdown.dataset.state = 'loading';
        booksContainer.replaceChildren();
        bookEmpty.hidden = true;
        bookError.hidden = true;
        bookPager.hidden = true;
        bookLoading.hidden = false;
    }

    async function fetchBooks() {
        const current = ++bookRequestId;
        bookRequest = new AbortController();
        try {
            const url = new URL(window.location.href);
            url.search = '';
            url.searchParams.set('handler', 'Books');
            url.searchParams.set('q', bookQuery);
            url.searchParams.set('page', String(bookPage));
            const response = await fetch(url, { signal: bookRequest.signal });
            if (!response.ok) throw new Error('Error de busqueda');
            /** @type {SearchPage<BookItem>} */
            const result = await response.json();
            if (current !== bookRequestId) return;
            const items = result.items || [];
            for (const item of items) {
                const option = document.createElement('div');
                option.className = 'book-option form-check px-4 py-2 border-bottom';
                const cb = document.createElement('input');
                cb.type = 'checkbox';
                cb.className = 'form-check-input book-checkbox';
                cb.id = `book_${item.id}`;
                cb.value = String(item.id);
                cb.dataset.title = item.title;
                cb.checked = selectedBooks.has(cb.value);
                const label = document.createElement('label');
                label.className = 'form-check-label w-100';
                label.htmlFor = cb.id;
                const title = document.createElement('span');
                title.className = 'fw-semibold';
                title.textContent = item.title;
                const availability = document.createElement('span');
                availability.className = item.availableCopies > 0 ? 'text-muted small ms-2' : 'badge bg-warning text-dark ms-2';
                availability.textContent = item.availableCopies > 0 ? `(Disponibles: ${item.availableCopies})` : 'Sin copias disponibles';
                label.append(title, availability);
                const detail = [item.isbn, item.publisher].filter(Boolean).join(' · ');
                if (detail) {
                    const subtitle = document.createElement('div');
                    subtitle.className = 'small text-muted';
                    subtitle.textContent = detail;
                    label.append(subtitle);
                }
                cb.addEventListener('change', () => {
                    if (cb.checked) selectedBooks.set(cb.value, item.title);
                    else selectedBooks.delete(cb.value);
                    renderSelectedBooks();
                });
                option.append(cb, label);
                booksContainer.append(option);
            }
            bookEmpty.hidden = items.length !== 0;
            bookPager.hidden = items.length === 0 && bookPage === 0;
            bookPrevious.disabled = bookPage === 0;
            bookNext.disabled = !result.hasMore;
            bookCount.textContent = `Página ${bookPage + 1} · ${items.length} libros`;
            bookDropdown.dataset.state = 'ready';
        } catch (error) {
            if (current !== bookRequestId) return;
            bookError.hidden = false;
            bookDropdown.dataset.state = 'error';
        } finally {
            if (current === bookRequestId) bookLoading.hidden = true;
        }
    }

    function openBooks() {
        if (!bookDropdown.hidden) return;
        bookQuery = bookSearch.value.trim();
        bookPage = 0;
        prepareBooks();
        fetchBooks();
    }
    bookSearch.addEventListener('focus', openBooks);
    bookSearch.addEventListener('click', openBooks);
    bookSearch.addEventListener('input', () => {
        bookQuery = bookSearch.value.trim();
        bookPage = 0;
        prepareBooks();
        bookTimer = window.setTimeout(fetchBooks, 300);
    });
    bookPrevious.addEventListener('click', () => {
        if (bookPage === 0) return;
        bookPage--; prepareBooks(); fetchBooks();
    });
    bookNext.addEventListener('click', () => {
        bookPage++; prepareBooks(); fetchBooks();
    });
    document.addEventListener('pointerdown', event => {
        if (event.target instanceof Node && !bookPicker.contains(event.target)) closeBooks();
    });
    bookPicker.addEventListener('keydown', event => {
        if (event.key === 'Escape') closeBooks();
        if (event.key === 'Enter' && event.target === bookSearch) {
            event.preventDefault();
            bookQuery = bookSearch.value.trim();
            bookPage = 0;
            prepareBooks(); fetchBooks();
        }
    });
    bookPicker.addEventListener('focusout', event => {
        if (event.relatedTarget instanceof Node && !bookPicker.contains(event.relatedTarget)) closeBooks();
    });
    renderSelectedBooks();

});
