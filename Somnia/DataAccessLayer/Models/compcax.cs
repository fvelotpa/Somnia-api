using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Caselle della composizione (configuratore)
/// </summary>
[PrimaryKey("codditt", "cca_codart", "cca_casid")]
[Table("compcax")]
[Index("codditt", "cca_codconf", "cca_codcas", Name = "compcax_codcas")]
public partial class compcax
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Riga progressivo [NON USATO]
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cca_riga { get; set; }

    /// <summary>
    /// Cod. articolo configurato
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string cca_codart { get; set; } = null!;

    /// <summary>
    /// Cod. configuratore/articolo neutro
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string cca_codconf { get; set; } = null!;

    /// <summary>
    /// cod. insieme -&gt; da CASELLX
    /// </summary>
    [Key]
    public int cca_casid { get; set; }

    /// <summary>
    /// descr. della casella speciale
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? cca_descompcas { get; set; }

    /// <summary>
    /// prezzo
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal cca_prezzo { get; set; }

    /// <summary>
    /// selezionata S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cca_selez { get; set; } = null!;

    /// <summary>
    /// misura numero (/misura)  indicata dall&apos;utente
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cca_misura { get; set; }

    /// <summary>
    /// livello (0= 1 =, 2=, 3 = 4= 5=) -&gt; da CASELLX
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cca_livello { get; set; } = null!;

    /// <summary>
    /// posizione  -&gt; da CASELLX
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string cca_posiz { get; set; } = null!;

    /// <summary>
    /// E&apos; un insieme S/N (N=ultimo livello, cioè casella vera e propria S= ha sotto delle caselle/insiemi)  -&gt; da CASELLX
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cca_summary { get; set; } = null!;

    /// <summary>
    /// cod ident. alfanumerico casella -&gt; da CASELLX
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? cca_codcas { get; set; }

    /// <summary>
    /// id. del casella padre(cioè di livello superiore)  -&gt; da CASELLX
    /// </summary>
    public int cca_uidpadre { get; set; }

    /// <summary>
    /// Descr. casella (/insieme)  -&gt; da CASELLX
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string cca_descase { get; set; } = null!;

    /// <summary>
    /// Descr. ridotta casella (per compos. descriz. art. configurato) -&gt; da CASELLX
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string cca_desridot { get; set; } = null!;

    /// <summary>
    /// casid (uid) del 1.o livello  -&gt; da CASELLX
    /// </summary>
    public int cca_uid0 { get; set; }

    /// <summary>
    /// uid del 2.o liv.  -&gt; da CASELLX
    /// </summary>
    public int cca_uid1 { get; set; }

    /// <summary>
    /// uid del 3.o liv.  -&gt; da CASELLX
    /// </summary>
    public int cca_uid2 { get; set; }

    /// <summary>
    /// uid del 4.o liv.  -&gt; da CASELLX
    /// </summary>
    public int cca_uid3 { get; set; }

    /// <summary>
    /// uid del 5.o liv.  -&gt; da CASELLX
    /// </summary>
    public int cca_uid4 { get; set; }

    /// <summary>
    /// uid del 6.o liv.  -&gt; da CASELLX
    /// </summary>
    public int cca_uid5 { get; set; }

    /// <summary>
    /// (solo per insiemi) : le caselle sotto sono : A=alternative 1 obblig. F=alternative nessuna obblig (facoltat) O=obbligatori uno o più (dipende dal flag sotto...)  -&gt; da CASELLX
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cca_insobbcas { get; set; } = null!;

    /// <summary>
    /// ( per caselle ed  insiemi) : è obblig la selezione/completamento di questa casella ? S/N  -&gt; da CASELLX
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cca_casobbcas { get; set; } = null!;

    /// <summary>
    /// Id. con S le caselle con prezzo di listino -&gt; da CASELLX
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cca_quotaz { get; set; } = null!;

    /// <summary>
    /// Id. con S caselle speciali (indicazione obblig. di testo) -&gt; da CASELLX
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cca_indtesto { get; set; } = null!;

    /// <summary>
    /// Id. con S caselle su cui è obblig. digitare un valore quantitativo (numero) -&gt; da CASELLX
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cca_indnum { get; set; } = null!;

    /// <summary>
    /// Casella di default in mancanza di selez. nell&apos;insieme S/N (solo foglie) -&gt; da CASELLX
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cca_default { get; set; } = null!;

    /// <summary>
    /// misura predefinita -&gt; da CASELLX
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cca_mispred { get; set; }

    /// <summary>
    /// Cod. Funzione per validazione riga configurazione (rest. True/False) (after) --&gt; da CASELLX
    /// </summary>
    public int cca_fvalcas { get; set; }

    /// <summary>
    /// cod ident. insieme corrsipondente nel conf. di liv. inferiore (semil. neutri presenti più volte) --&gt; da CASELLX
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? cca_codinscorr { get; set; }

    /// <summary>
    /// cod ident. casella corrsipondente nel conf. di liv. inferiore (semil. neutri presenti più volte)  --&gt; da CASELLX
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? cca_codcascorr { get; set; }

    /// <summary>
    /// Considera come casella che in precedenza era sottintesa --&gt; da CASELLX
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cca_conssel { get; set; } = null!;

    /// <summary>
    /// Misura sottintesa (solo nel caso di casella in precedenza sottintesa) --&gt; da CASELLX
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cca_consmis { get; set; }

    /// <summary>
    /// editabile selezione S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cca_editsel { get; set; } = null!;

    /// <summary>
    /// editabile testo S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cca_edittesto { get; set; } = null!;

    /// <summary>
    /// editabile misura S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cca_editmis { get; set; } = null!;

    /// <summary>
    /// editabile prezzo S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cca_editprz { get; set; } = null!;

    /// <summary>
    /// posizione del 1.o livello --&gt; da CASELLX
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string cca_posiz0 { get; set; } = null!;

    /// <summary>
    /// posizione del 2.o livello --&gt; da CASELLX
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string cca_posiz1 { get; set; } = null!;

    /// <summary>
    /// posizione del 3.o liv --&gt; da CASELLX
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string cca_posiz2 { get; set; } = null!;

    /// <summary>
    /// posizione del 4.o liv --&gt; da CASELLX
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string cca_posiz3 { get; set; } = null!;

    /// <summary>
    /// posizione del 5.o liv --&gt; da CASELLX
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string cca_posiz4 { get; set; } = null!;

    /// <summary>
    /// posizione del 6.o liv --&gt; da CASELLX
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string cca_posiz5 { get; set; } = null!;

    /// <summary>
    /// Cod. Funzione (restituisce double) per la determinazione del campo prezzo (cca_prezzo sulla casella) --&gt; CONFPROC
    /// </summary>
    public int cca_fprezzo { get; set; }

    /// <summary>
    /// prezzo lordo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cca_prezzol { get; set; }

    /// <summary>
    /// 1.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cca_scont1 { get; set; }

    /// <summary>
    /// 2.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cca_scont2 { get; set; }

    /// <summary>
    /// 3.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cca_scont3 { get; set; }

    /// <summary>
    /// 4.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cca_scont4 { get; set; }

    /// <summary>
    /// 5.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cca_scont5 { get; set; }

    /// <summary>
    /// 6.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cca_scont6 { get; set; }

    /// <summary>
    /// Variante che va nel codice
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cca_codice { get; set; } = null!;

    /// <summary>
    /// Lunghezza della variante nel codice
    /// </summary>
    public short cca_lung { get; set; }

    /// <summary>
    /// Valore per codifica
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? cca_valcod { get; set; }

    /// <summary>
    /// Variante rappresentativa del cliente
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cca_cliente { get; set; } = null!;

    /// <summary>
    /// Cod. Variante (TABVARI)
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string? cca_codvari { get; set; }

    /// <summary>
    /// Voce di listino
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? cca_vocelist { get; set; }

    [ForeignKey("cca_codart, codditt")]
    [InverseProperty("compcaxes")]
    public virtual composix composix { get; set; } = null!;
}
