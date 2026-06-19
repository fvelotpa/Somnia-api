using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Oggetti allegati a clienti/forn./articoli/ecc.
/// </summary>
[PrimaryKey("ao_progress", "codditt")]
[Table("allole")]
[Index("ao_tipodoc", "ao_annodoc", "ao_seriedoc", "ao_numdoc", Name = "allole_chaive_3")]
[Index("ao_strcod", Name = "allole_chiave_2")]
public partial class allole
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Tipo oggetto di riferimento C=conto A=articolo D=di.ba.   &apos;O&apos;=ordine  &apos;K&apos;=commessa  &apos;M&apos;=doc. magazz.  &apos;V&apos;=altro  &apos;L&apos;=lotto N=matricola P=partite cont. R=lead !=offerta J=opp Y=chiam X=cont F=faq, &apos;E&apos;=Ciclo (se gestiti Cicli Esterni), &apos;W&apos; = firme di task workflow, &apos;G&apos; = reg. CG no partite, sono ad uso rivenditore &apos;0&apos;, &apos;1&apos;, &apos;2&apos;, &apos;3&apos;, &apos;4&apos;, &apos;5&apos;, &apos;6&apos;, &apos;7&apos; &apos;8&apos;, &apos;9&apos;
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string ao_tipo { get; set; } = null!;

    /// <summary>
    /// Codice Oggetto di riferimento (conto, ecc)
    /// </summary>
    public int ao_codice { get; set; }

    /// <summary>
    /// Numero progressivo
    /// </summary>
    [Key]
    public int ao_progress { get; set; }

    /// <summary>
    /// Codice oggetto di riferimento (codart, ecc)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string ao_strcod { get; set; } = null!;

    /// <summary>
    /// Tipo doc (ordini e doc. di magazz.) O/R/M/ ecc. (offerta = &apos;!&apos;)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ao_tipodoc { get; set; } = null!;

    /// <summary>
    /// Anno doc (ordini e doc. di magazzino)
    /// </summary>
    public short ao_annodoc { get; set; }

    /// <summary>
    /// Serie doc. (ordini, doc. magazzino)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ao_seriedoc { get; set; } = null!;

    /// <summary>
    /// Numero doc. (ordini o doc. magazzino), ID task workflow, ID attività pre.
    /// </summary>
    public int ao_numdoc { get; set; }

    /// <summary>
    /// Riga doc. (ordini, doc. di magazzino) ; se offerta, = versione offerta; se gest. chia. = ID attività fatt.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ao_rigadoc { get; set; }

    /// <summary>
    /// Num. commessa
    /// </summary>
    public int ao_commeca { get; set; }

    /// <summary>
    /// Num lotto
    /// </summary>
    public int ao_lotto { get; set; }

    /// <summary>
    /// Num.  matricola
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string ao_matric { get; set; } = null!;

    /// <summary>
    /// Descrizione oggetto allegato
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ao_descr { get; set; }

    /// <summary>
    /// Classe Oggetto allegato
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string ao_classe { get; set; } = null!;

    /// <summary>
    /// Classe Ole dell&apos;oggetto allegato
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string ao_classeole { get; set; } = null!;

    /// <summary>
    /// Oggetto OLE
    /// </summary>
    public byte[]? ao_ole { get; set; }

    /// <summary>
    /// Descrizione oggetto allegato 2.a parte
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ao_descr2 { get; set; }

    /// <summary>
    /// Argomento dell&apos;oggetto allegato
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? ao_argom { get; set; }

    /// <summary>
    /// Data ult. aggiornamento (sistema)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ao_ultagg { get; set; }

    /// <summary>
    /// Data ins. (utente)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ao_datins { get; set; }

    /// <summary>
    /// Ubicazione fisica di archiviazione
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? ao_ubicaz { get; set; }

    /// <summary>
    /// Autore
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? ao_autore { get; set; }

    /// <summary>
    /// Redattore
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? ao_redattore { get; set; }

    public int ao_progresl { get; set; }

    /// <summary>
    /// Nome cartella (percorso relativo o assoluto)
    /// </summary>
    [StringLength(255)]
    public string? ao_cartella { get; set; }

    /// <summary>
    /// Nome file
    /// </summary>
    [StringLength(255)]
    public string? ao_nomedoc { get; set; }

    /// <summary>
    /// Tipo record : O=Oggetto Ole  F=riferimento a file/documento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ao_tipork { get; set; } = null!;

    /// <summary>
    /// Codice conto (anagra) di contropartita (es. voce di costo/ricavo)
    /// </summary>
    public int ao_controp { get; set; }

    /// <summary>
    /// Cod. lead (solo per offerte, tipicamente) -&gt; leads &apos; sin qui rel 11
    /// </summary>
    public int ao_codlead { get; set; }

    /// <summary>
    /// cod. opportunità (NON GESTITO, al momento, oggetti associati alla opportunità)
    /// </summary>
    public int ao_codoppo { get; set; }

    /// <summary>
    /// cod. id chiamata assistenza
    /// </summary>
    public int ao_codchia { get; set; }

    /// <summary>
    /// numero contratto di assistenza
    /// </summary>
    public int ao_numcontr { get; set; }

    /// <summary>
    /// Fattura elettronica: tipo allegato (TXT, XML, DOC, DOCX, PDF). se impostato verrà allegato alla fattura elettronica
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? ao_tipofe { get; set; }

    /// <summary>
    /// Data registrazione prima nota
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ao_datregpn { get; set; }

    /// <summary>
    /// Numero registrazione prima nota
    /// </summary>
    public int ao_numregpn { get; set; }

    /// <summary>
    /// Versione Distinta Base\Ciclo (se attiva la gestione delle versioni)
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string ao_vers { get; set; } = null!;

    /// <summary>
    /// Codice Ciclo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string ao_codcicl { get; set; } = null!;

    /// <summary>
    /// Cod. classificazione oggetto ole
    /// </summary>
    public short ao_codaocl { get; set; }

    /// <summary>
    /// Codice obiettivo
    /// </summary>
    public int ao_codobi { get; set; }

    /// <summary>
    /// Operatore in fase di inserimento
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string ao_opins { get; set; } = null!;

    /// <summary>
    /// Operatore dell&apos;ultima modifica
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string ao_opnome { get; set; } = null!;

    /// <summary>
    /// Programma chiamante
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string ao_child { get; set; } = null!;
}
