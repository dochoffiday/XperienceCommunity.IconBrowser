import React, { useState, useMemo, useEffect } from 'react';
import { usePageCommand } from '@kentico/xperience-admin-base';
import { Button, ButtonColor, Icon, KXIconSets } from '@kentico/xperience-admin-components';

type DefaultIconName = keyof (typeof KXIconSets)['xp-default-icon-set'];

const ALL_ICONS = Object.keys(KXIconSets['xp-default-icon-set']) as DefaultIconName[];

const styles: Record<string, React.CSSProperties> = {
    wrapper: {
        padding: '32px',
        fontFamily: 'inherit',
    },
    header: {
        marginBottom: '16px',
    },
    title: {
        fontSize: '24px',
        fontWeight: 600,
        margin: '0 0 8px',
    },
    count: {
        fontSize: '13px',
        color: 'var(--color-text-secondary, #666)',
        margin: 0,
    },
    search: {
        display: 'block',
        width: '100%',
        maxWidth: '360px',
        padding: '8px 12px',
        fontSize: '14px',
        border: '1px solid var(--color-border-default, #ccc)',
        borderRadius: '4px',
        marginBottom: '24px',
        boxSizing: 'border-box',
        background: 'var(--color-background-default, #fff)',
        color: 'var(--color-text-default, #333)',
        outline: 'none',
    },
    grid: {
        display: 'grid',
        gridTemplateColumns: 'repeat(auto-fill, minmax(160px, 1fr))',
        gap: '12px',
    },
    card: {
        display: 'flex',
        flexDirection: 'column',
        alignItems: 'center',
        gap: '8px',
        padding: '16px 8px',
        border: '1px solid var(--color-border-default, #e0e0e0)',
        borderRadius: '6px',
        cursor: 'pointer',
        background: 'var(--color-background-default, #fff)',
        transition: 'border-color 0.15s, background 0.15s',
        position: 'relative',
    },
    cardHovered: {
        borderColor: 'var(--color-border-active, #0070f3)',
        background: 'var(--color-background-hover, #f0f7ff)',
    },
    iconName: {
        fontSize: '11px',
        color: 'var(--color-text-secondary, #555)',
        textAlign: 'center',
        wordBreak: 'break-all',
        lineHeight: 1.3,
    },
    copied: {
        position: 'absolute',
        top: '4px',
        right: '6px',
        fontSize: '10px',
        color: 'var(--color-text-success, #28a745)',
        fontWeight: 600,
    },
    empty: {
        color: 'var(--color-text-secondary, #888)',
        gridColumn: '1 / -1',
        padding: '32px 0',
        textAlign: 'center',
    },
    suggest: {
        marginBottom: '32px',
        paddingBottom: '24px',
        borderBottom: '1px solid var(--color-border-default, #e0e0e0)',
    },
    suggestLabel: {
        display: 'block',
        fontSize: '14px',
        fontWeight: 600,
        marginBottom: '8px',
    },
    suggestRow: {
        display: 'flex',
        flexWrap: 'wrap',
        alignItems: 'center',
        gap: '12px',
        marginBottom: '8px',
    },
    suggestHeading: {
        fontSize: '14px',
        fontWeight: 600,
        margin: '16px 0 8px',
    },
};

const IconCard = ({ name, hint, children }: { name: string; hint?: string; children: React.ReactNode }) => {
    const [hovered, setHovered] = useState(false);
    const [copied, setCopied] = useState(false);

    const copy = () => {
        navigator.clipboard?.writeText(name).then(() => {
            setCopied(true);
            setTimeout(() => setCopied(false), 1500);
        });
    };

    return (
        <div
            style={{ ...styles.card, ...(hovered ? styles.cardHovered : {}) }}
            onMouseEnter={() => setHovered(true)}
            onMouseLeave={() => setHovered(false)}
            onClick={copy}
            title={hint ? `Click to copy: ${name}\n${hint}` : `Click to copy: ${name}`}
        >
            {copied && <span style={styles.copied}>Copied!</span>}
            {children}
            <span style={styles.iconName}>{name}</span>
        </div>
    );
};

const WIDGET_ICON_FONT = 'icon-browser-widget-icons';

interface WidgetIcon {
    readonly name: string;
    readonly glyph: string;
    readonly aliases: string[];
}

// Kentico's icon- font, sent by the page as base64. It is built from bytes rather than a URL,
// so nothing is fetched and no font-src rule applies.
const useWidgetIconFont = (font?: string) => {
    useEffect(() => {
        if (!font) {
            return undefined;
        }

        const face = new FontFace(WIDGET_ICON_FONT, Uint8Array.from(atob(font), c => c.charCodeAt(0)));
        document.fonts.add(face);

        return () => {
            document.fonts.delete(face);
        };
    }, [font]);
};

const WidgetGlyph = ({ glyph }: { readonly glyph?: string }) => (
    <span style={{ fontFamily: WIDGET_ICON_FONT, fontSize: '24px', lineHeight: 1 }}>{glyph}</span>
);

interface IconSearchArguments {
    readonly description: string;
    readonly xperienceIcons: string[];
}

interface IconSearchResult {
    readonly xperienceIcons?: string[];
    readonly widgetIcons?: WidgetIcon[];
    readonly errorMessage?: string;
}

const Suggestions = ({ title, cards }: { readonly title: string; readonly cards: React.ReactNode[] }) => (
    <>
        <h2 style={styles.suggestHeading}>{title}</h2>
        {cards.length === 0
            ? <p style={styles.count}>No suggestions.</p>
            : <div style={styles.grid}>{cards}</div>
        }
    </>
);

// Asks AIRA which icons suit a description. It has its own box and button, apart from the filter,
// because each search costs credits and so nothing is sent while typing.
const IconSuggester = () => {
    const [description, setDescription] = useState('');
    const [result, setResult] = useState<IconSearchResult>();
    const [isSearching, setIsSearching] = useState(false);

    const searchIcons = usePageCommand<IconSearchResult, IconSearchArguments>('SearchIcons', {
        after: response => setResult(response),
    });

    const canSearch = !isSearching && description.trim() !== '';

    const search = () => {
        if (!canSearch) {
            return;
        }

        setIsSearching(true);
        setResult(undefined);
        searchIcons.execute({ description, xperienceIcons: ALL_ICONS }).finally(() => setIsSearching(false));
    };

    return (
        <div style={styles.suggest}>
            <label style={styles.suggestLabel} htmlFor="icon-browser-description">Describe what you need an icon for</label>
            <div style={styles.suggestRow}>
                <input
                    id="icon-browser-description"
                    style={{ ...styles.search, marginBottom: 0 }}
                    type="text"
                    maxLength={200}
                    placeholder="A list of upcoming events"
                    value={description}
                    onChange={e => setDescription(e.target.value)}
                    onKeyDown={e => e.key === 'Enter' && search()}
                />
                <Button label="Suggest icons" color={ButtonColor.Primary} inProgress={isSearching} disabled={!canSearch} onClick={search} />
            </div>
            <p style={styles.count}>Suggests 5 Xperience and 5 widget icons. Each search uses AIRA credits.</p>
            {result?.errorMessage && <p role="alert">{result.errorMessage}</p>}
            {result && !result.errorMessage && (
                <>
                    <Suggestions
                        title="Xperience Icons"
                        cards={(result.xperienceIcons ?? []).map(name => (
                            <IconCard key={name} name={name}>
                                <Icon name={name as DefaultIconName} />
                            </IconCard>
                        ))}
                    />
                    <Suggestions
                        title="Widget Icons"
                        cards={(result.widgetIcons ?? []).map(icon => (
                            <IconCard key={icon.name} name={icon.name}>
                                <WidgetGlyph glyph={icon.glyph} />
                            </IconCard>
                        ))}
                    />
                </>
            )}
        </div>
    );
};

// The heading, count, suggester, filter and grid that both tabs share.
const IconGallery = ({ title, names, renderIcon, note, aliasesOf, aiSuggestionsEnabled }: {
    readonly title: string;
    readonly aiSuggestionsEnabled?: boolean;
    readonly names: string[];
    readonly renderIcon: (name: string) => React.ReactNode;
    // Other names for the same icon: the filter finds them and the card's tooltip lists them.
    readonly aliasesOf?: (name: string) => string[] | undefined;
    readonly note?: React.ReactNode;
}) => {
    const [query, setQuery] = useState('');

    const filtered = useMemo(() => {
        const q = query.trim().toLowerCase();
        return q ? names.filter(n => [n, ...(aliasesOf?.(n) ?? [])].some(x => x.includes(q))) : names;
    }, [names, query, aliasesOf]);

    return (
        <div style={styles.wrapper}>
            <div style={styles.header}>
                <h1 style={styles.title}>{title}</h1>
                <p style={styles.count}>{filtered.length} of {names.length} icons</p>
            </div>
            {note && <p style={{ fontSize: '13px', marginBottom: '16px' }}>{note}</p>}
            {aiSuggestionsEnabled && <IconSuggester />}
            <input
                style={styles.search}
                type="search"
                placeholder="Filter icons…"
                value={query}
                onChange={e => setQuery(e.target.value)}
                autoFocus
            />
            <div style={styles.grid}>
                {filtered.length === 0
                    ? <p style={styles.empty}>No icons match &ldquo;{query}&rdquo;</p>
                    : filtered.map(name => (
                        <IconCard key={name} name={name} hint={aliasesOf?.(name)?.length ? `Also: ${aliasesOf(name).join(', ')}` : undefined}>
                            {renderIcon(name)}
                        </IconCard>
                    ))
                }
            </div>
        </div>
    );
};

interface TemplateProperties {
    readonly font?: string;
    readonly aiSuggestionsEnabled?: boolean;
}

// The widget font is needed here too, for the widget icons among the suggestions.
export const XperienceIconsTemplate = ({ font, aiSuggestionsEnabled }: TemplateProperties) => {
    useWidgetIconFont(font);

    return (
        <IconGallery
            title="Xperience Icons"
            aiSuggestionsEnabled={aiSuggestionsEnabled}
            names={ALL_ICONS}
            renderIcon={name => <Icon name={name as DefaultIconName} />}
        />
    );
};

interface WidgetIconsTemplateProperties extends TemplateProperties {
    readonly icons: WidgetIcon[];
    readonly errorMessage?: string;
}

export const WidgetIconsTemplate = ({ icons, font, aiSuggestionsEnabled, errorMessage }: WidgetIconsTemplateProperties) => {
    useWidgetIconFont(font);

    const names = useMemo(() => icons.map(x => x.name), [icons]);
    const iconsByName = useMemo(() => new Map(icons.map(x => [x.name, x])), [icons]);

    return (
        <IconGallery
            title="Widget Icons"
            aiSuggestionsEnabled={aiSuggestionsEnabled}
            names={names}
            aliasesOf={name => iconsByName.get(name)?.aliases}
            renderIcon={name => <WidgetGlyph glyph={iconsByName.get(name)?.glyph} />}
            note={errorMessage ?? (
                <>
                    Use these as the <code>IconClass</code> of a widget, section or form component. Kentico's own list, for its latest version:{' '}
                    <a href="https://devnet.kentico.com/docs/icon-list/index.html" target="_blank" rel="noreferrer">
                        https://devnet.kentico.com/docs/icon-list/index.html
                    </a>
                </>
            )}
        />
    );
};
