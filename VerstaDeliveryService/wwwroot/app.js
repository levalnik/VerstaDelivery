const {useState, useEffect} = React;

function toDateInputValue(date) {
    const local = new Date(date);
    local.setMinutes(date.getMinutes() - date.getTimezoneOffset());
    return local.toISOString().slice(0, 10);
}

function App() {
    const [orders, setOrders] = useState([]);
    const [selectedOrder, setSelectedOrder] = useState(null);
    const [form, setForm] = useState({
        senderCity: '',
        senderAddress: '',
        recipientCity: '',
        recipientAddress: '',
        weight: 1,
        pickupDate: toDateInputValue(new Date())
    });
    const [isSaving, setIsSaving] = useState(false);
    const [error, setError] = useState('');

    useEffect(() => {
        fetchOrders();
    }, []);

    async function fetchOrders() {
        const response = await fetch('/api/orders');
        const data = await response.json();
        setOrders(data);
    }

    async function createOrder(event) {
        event.preventDefault();
        setError('');
        setIsSaving(true);

        const payload = {
            senderCity: form.senderCity,
            senderAddress: form.senderAddress,
            recipientCity: form.recipientCity,
            recipientAddress: form.recipientAddress,
            weight: Number(form.weight),
            pickupDate: form.pickupDate
        };

        try {
            const response = await fetch('/api/orders', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(payload)
            });

            if (!response.ok) {
                const data = await response.json();
                throw new Error(
                    data.error || 'Не удалось создать заказ'
                );
            }

            const created = await response.json();
            setOrders([created, ...orders]);
            setSelectedOrder(created);
            setForm({
                senderCity: '',
                senderAddress: '',
                recipientCity: '',
                recipientAddress: '',
                weight: 1,
                pickupDate: toDateInputValue(new Date())
            });

        } catch (err) {
            setError(err.message || 'Не удалось сохранить заказ');
        } finally {
            setIsSaving(false);
        }
    }

    return (
        <div className="app-shell">
            <header className="topbar">
                <div>
                    <h1>Versta Delivery</h1>
                </div>
                <div className="topbar-badge">
                    <span className="dot"/>
                    {orders.length} активных заказов
                </div>
            </header>

            <div className="summary-grid">
                <div className="summary-card accent">
                    <span>Всего заказов</span>
                    <strong>{orders.length}</strong>
                </div>
                <div className="summary-card">
                    <span>Выбрано</span>
                    <strong>{selectedOrder ? `№ ${selectedOrder.orderId}` : '—'}</strong>
                </div>
            </div>

            <div className="content-grid">
                <form className="panel form-panel" onSubmit={createOrder}>
                    <div className="panel-header">
                        <h2>Новый заказ</h2>
                        <span className="panel-tag">Создание</span>
                    </div>

                    {error && <div className="error-banner">{error}</div>}

                    <div className="field-grid">
                        <label>
                            <span>Город отправителя</span>
                            <input
                                type="text"
                                value={form.senderCity}
                                onChange={(e) => setForm({...form, senderCity: e.target.value})}
                                required
                            />
                        </label>

                        <label>
                            <span>Адрес отправителя</span>
                            <input
                                type="text"
                                value={form.senderAddress}
                                onChange={(e) => setForm({...form, senderAddress: e.target.value})}
                                required
                            />
                        </label>

                        <label>
                            <span>Город получателя</span>
                            <input
                                type="text"
                                value={form.recipientCity}
                                onChange={(e) => setForm({...form, recipientCity: e.target.value})}
                                required
                            />
                        </label>

                        <label>
                            <span>Адрес получателя</span>
                            <input
                                type="text"
                                value={form.recipientAddress}
                                onChange={(e) => setForm({...form, recipientAddress: e.target.value})}
                                required
                            />
                        </label>

                        <label>
                            <span>Вес груза</span>
                            <input
                                type="number"
                                min="0.1"
                                step="0.1"
                                value={form.weight}
                                onChange={(e) => setForm({...form, weight: e.target.value})}
                                required
                            />
                        </label>

                        <label>
                            <span>Дата забора груза</span>
                            <input
                                type="date"
                                value={form.pickupDate}
                                onChange={(e) => setForm({...form, pickupDate: e.target.value})}
                                required
                            />
                        </label>
                    </div>

                    <button type="submit" disabled={isSaving}>
                        {isSaving ? 'Сохраняем...' : 'Создать заказ'}
                    </button>
                </form>

                <aside className="panel list-panel">
                    <div className="panel-header">
                        <h2>Список заказов</h2>
                        <span className="panel-tag muted">{orders.length} шт.</span>
                    </div>

                    {orders.length === 0 && <p className="empty-state">Заказов пока нет.</p>}

                    {orders.map((order) => (
                        <div
                            key={order.orderId}
                            className={`order-item ${selectedOrder && selectedOrder.orderId === order.orderId ? 'active' : ''}`}
                            onClick={() => setSelectedOrder(order)}
                        >
                            <div className="route-row">
                                <span className="route-label">Заказ № {order.orderId}</span>
                                <span className="route-time">{order.pickupDate}</span>
                            </div>
                            <div className="route-city">{order.senderCity} → {order.recipientCity}</div>
                            <div className="route-meta">Вес: {order.weight} кг</div>
                        </div>
                    ))}
                </aside>
            </div>

            {selectedOrder && (
                <section className="panel details-panel">
                    <div className="panel-header">
                        <h2>Детали заказа</h2>
                        <span className="panel-tag success">Подтвержден</span>
                    </div>

                    <div className="details-grid">
                        <div><span>Номер заказа</span><strong>{selectedOrder.orderId}</strong></div>
                        <div><span>Город отправителя</span><strong>{selectedOrder.senderCity}</strong></div>
                        <div><span>Адрес отправителя</span><strong>{selectedOrder.senderAddress}</strong></div>
                        <div><span>Город получателя</span><strong>{selectedOrder.recipientCity}</strong></div>
                        <div><span>Адрес получателя</span><strong>{selectedOrder.recipientAddress}</strong></div>
                        <div><span>Вес груза</span><strong>{selectedOrder.weight} кг</strong></div>
                        <div><span>Дата забора</span><strong>{selectedOrder.pickupDate}</strong></div>
                        <div><span>Создан</span><strong>{new Date(selectedOrder.createdAt).toLocaleString()}</strong>
                        </div>
                    </div>
                </section>
            )}
        </div>
    );
}

ReactDOM.createRoot(document.getElementById('root')).render(<App/>);
