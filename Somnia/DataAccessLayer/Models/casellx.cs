using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Caselle configuratore
/// </summary>
[PrimaryKey("ca_codconf", "ca_casid", "codditt")]
[Table("casellx")]
public partial class casellx
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. articolo (neutro)
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string ca_codconf { get; set; } = null!;

    /// <summary>
    /// identif. casella
    /// </summary>
    [Key]
    public int ca_casid { get; set; }

    /// <summary>
    /// livello (0= 1 =, 2=, 3 = 4= 5=)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ca_livello { get; set; } = null!;

    /// <summary>
    /// posizione
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string ca_posiz { get; set; } = null!;

    /// <summary>
    /// gruppo di caselle (per raggrupp. ai fini  delle regole...)?
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string ca_grupr { get; set; } = null!;

    /// <summary>
    /// E&apos; un insieme S/N (N=ultimo livello, cioè casella vera e propria S= ha sotto delle caselle/insiemi)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ca_summary { get; set; } = null!;

    /// <summary>
    /// cod ident. casella !!!!
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? ca_codcas { get; set; }

    /// <summary>
    /// cod ident. insieme (= casella padre) (a cui il campo precedente si riferisce)
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? ca_codins { get; set; }

    /// <summary>
    /// id. del casella padre(cioè di livello superiore)
    /// </summary>
    public int ca_uidpadre { get; set; }

    /// <summary>
    /// Descr. casella (/insieme)
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string ca_descase { get; set; } = null!;

    /// <summary>
    /// Descr. ridotta casella (per compos. descriz. art. configurato)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string ca_desridot { get; set; } = null!;

    /// <summary>
    /// Id. con S le caselle con prezzo di listino
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ca_quotaz { get; set; } = null!;

    /// <summary>
    /// Id. con S caselle speciali (indicazione obblig. di testo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ca_indtesto { get; set; } = null!;

    /// <summary>
    /// Id. con S caselle su cui è obblig. digitare un valore quantitativo (numero)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ca_indnum { get; set; } = null!;

    /// <summary>
    /// Casella di default in mancanza di selez. nell&apos;insieme S/N (solo foglie)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ca_default { get; set; } = null!;

    /// <summary>
    /// misura predefinita
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ca_mispred { get; set; }

    /// <summary>
    /// Data inizio validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ca_dtinval { get; set; }

    /// <summary>
    /// Data fine validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ca_dtfival { get; set; }

    /// <summary>
    /// data ora creazione/modifica record
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ca_ultagg { get; set; }

    /// <summary>
    /// data ora creazione record
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ca_datins { get; set; }

    /// <summary>
    /// Nome utente creatore del record
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? ca_opnomeo { get; set; }

    /// <summary>
    /// Nome utente creatore/modificatore del record
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? ca_opnome { get; set; }

    /// <summary>
    /// note (memo)
    /// </summary>
    [Unicode(false)]
    public string? ca_note { get; set; }

    /// <summary>
    /// posizione del 1.o livello
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string ca_posiz0 { get; set; } = null!;

    /// <summary>
    /// casid (uid) del 1.o livello
    /// </summary>
    public int ca_uid0 { get; set; }

    /// <summary>
    /// posizione del 2.o livello
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string ca_posiz1 { get; set; } = null!;

    /// <summary>
    /// uid del 2.o liv.
    /// </summary>
    public int ca_uid1 { get; set; }

    /// <summary>
    /// posizione del 3.o liv
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string ca_posiz2 { get; set; } = null!;

    /// <summary>
    /// uid del 3.o liv
    /// </summary>
    public int ca_uid2 { get; set; }

    /// <summary>
    /// posizione del 4.o liv
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string ca_posiz3 { get; set; } = null!;

    /// <summary>
    /// uid del 4.o liv
    /// </summary>
    public int ca_uid3 { get; set; }

    /// <summary>
    /// posizione del5.o liv
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string ca_posiz4 { get; set; } = null!;

    /// <summary>
    /// uid del 5.o liv
    /// </summary>
    public int ca_uid4 { get; set; }

    /// <summary>
    /// posizione del 6.o liv
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string ca_posiz5 { get; set; } = null!;

    /// <summary>
    /// uid del 6.o liv
    /// </summary>
    public int ca_uid5 { get; set; }

    /// <summary>
    /// cod insieme 1.0 liv.
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? ca_codins0 { get; set; }

    /// <summary>
    /// cod insieme
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? ca_codins1 { get; set; }

    /// <summary>
    /// cod insieme
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? ca_codins2 { get; set; }

    /// <summary>
    /// cod insieme
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? ca_codins3 { get; set; }

    /// <summary>
    /// cod insieme
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? ca_codins4 { get; set; }

    /// <summary>
    /// cod insieme
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? ca_codins5 { get; set; }

    /// <summary>
    /// cod ident. insieme corrsipondente nel conf. di liv. inferiore (semil. neutri presenti più volte)
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? ca_codinscorr { get; set; }

    /// <summary>
    /// cod ident. casella corrsipondente nel conf. di liv. inferiore (semil. neutri presenti più volte)
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? ca_codcascorr { get; set; }

    /// <summary>
    /// cod. schema di configurazione (da cui è prelevato)
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? ca_codscco { get; set; }

    /// <summary>
    /// identif. casella nello schema di configurazione
    /// </summary>
    public int ca_casidscso { get; set; }

    /// <summary>
    /// Cod. Funzione per validazione riga configurazione (rest. True/false) (after) --&gt; CONFPROC
    /// </summary>
    public int ca_fvalcas { get; set; }

    /// <summary>
    /// routine per iniz. variabili successive  configurazione (rest. True/false) (after)
    /// </summary>
    [Unicode(false)]
    public string? ca_finizcass { get; set; }

    /// <summary>
    /// (solo per insiemi): le caselle sotto sono : A=alternative 1 obblig. F=alternative nessuna obblig (facoltat) O=obbligatori uno o più (dipende dal flag sotto...)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ca_insobbcas { get; set; } = null!;

    /// <summary>
    /// ( per caselle ed  insiemi): è obblig la selezione/completamento di questa casella ? S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ca_casobbcas { get; set; } = null!;

    /// <summary>
    /// Considera come casella che in precedenza era sottintesa
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ca_conssel { get; set; } = null!;

    /// <summary>
    /// Misura sottintesa (solo nel caso di casella in precedenza sottintesa)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ca_consmis { get; set; }

    /// <summary>
    /// Cod. Funzione (restituisce double) per la determinazione del campo prezzo (cca_prezzo sulla casella) --&gt; CONFPROC
    /// </summary>
    public int ca_fprezzo { get; set; }

    /// <summary>
    /// Variante che va nel codice
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ca_codice { get; set; } = null!;

    /// <summary>
    /// Lunghezza della variante nel codice
    /// </summary>
    public short ca_lung { get; set; }

    /// <summary>
    /// Valore per codifica
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? ca_valcod { get; set; }

    /// <summary>
    /// Variante rappresentativa del cliente
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ca_cliente { get; set; } = null!;

    /// <summary>
    /// Cod. Variante (TABVARI)
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string? ca_codvari { get; set; }

    /// <summary>
    /// Voce di listino
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ca_vocelist { get; set; }

    [ForeignKey("ca_codconf, codditt")]
    [InverseProperty("casellxes")]
    public virtual artconf artconf { get; set; } = null!;
}
