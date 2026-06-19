using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tts_progr", "codditt")]
[Table("TTSTNMRP")]
[Index("tts_codart", "tts_fase", "tts_codmaga", "tts_commeca", Name = "TTSTNMRP_key2")]
public partial class TTSTNMRP
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Instid
    /// </summary>
    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Contatore (per l&apos;ordine di stampa del report)
    /// </summary>
    [Key]
    public int tts_progr { get; set; }

    /// <summary>
    /// tipo rk F=fabbisogno D=ordine/dispon.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tts_tipork { get; set; } = null!;

    /// <summary>
    /// (livello descrittivo: es. .2........ ..3....... ecc. )
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string tts_liv { get; set; } = null!;

    /// <summary>
    /// progr. di zzassdisp (se dovesse servire)
    /// </summary>
    public int tts_ttaprogr { get; set; }

    /// <summary>
    /// Codice articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tts_codart { get; set; } = null!;

    /// <summary>
    /// Magazzino
    /// </summary>
    public short tts_codmaga { get; set; }

    /// <summary>
    /// Commessa su ordini/impegni/magazzino
    /// </summary>
    public int tts_commeca { get; set; }

    /// <summary>
    /// Fase (per i soli articoli gestiti a fase)
    /// </summary>
    public short tts_fase { get; set; }

    /// <summary>
    /// Giacenza corrente (riferimento disponibilità)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tts_dsgiac { get; set; } = null!;

    /// <summary>
    /// fabb. implicito, se fabbisogno (se S)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tts_faimpl { get; set; } = null!;

    /// <summary>
    /// Quantità (del fabb. o dell&apos;ordine/dispon : se movord, il residuo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tts_quant { get; set; }

    /// <summary>
    /// Quantità ordinata (se movord l&apos;intero, else la qta di zzassdisp)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tts_quaord { get; set; }

    /// <summary>
    /// Quantità evasa (se movord)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tts_quaeva { get; set; }

    /// <summary>
    /// Quantità prenotata (se movord)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tts_quapre { get; set; }

    /// <summary>
    /// Tipo ordine/imp
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tts_fatipork { get; set; } = null!;

    /// <summary>
    /// Anno ordine/imp
    /// </summary>
    public short tts_faanno { get; set; }

    /// <summary>
    /// Serie ordine/imp
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tts_faserie { get; set; } = null!;

    /// <summary>
    /// Numero ordine )
    /// </summary>
    public int tts_fanumord { get; set; }

    /// <summary>
    /// Riga ordine
    /// </summary>
    public int tts_fariga { get; set; }

    /// <summary>
    /// Lista di produzione
    /// </summary>
    public int tts_faprogrlp { get; set; }

    /// <summary>
    /// Prev. di vendita
    /// </summary>
    public int tts_faprogrpv { get; set; }

    /// <summary>
    /// Proposta d&apos;ordine
    /// </summary>
    public int tts_faprogrol { get; set; }

    /// <summary>
    /// Proposta d&apos;ordine TEMPORANEA
    /// </summary>
    public int tts_fatprogrol { get; set; }

    /// <summary>
    /// Data consegna
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tts_fadatcons { get; set; }

    /// <summary>
    /// TaskId
    /// </summary>
    public int tts_fataskid { get; set; }

    /// <summary>
    /// Commessa su ordini/impegni
    /// </summary>
    public int tts_commecaord { get; set; }

    /// <summary>
    /// 0=disponibilità libera, 1=disponibilità utilizzata (non so se serve...non serve se libera)
    /// </summary>
    public short tts_libera { get; set; }

    /// <summary>
    /// Data ordine / ordlist
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tts_datord { get; set; }

    /// <summary>
    /// cod. fornitore (se movord/ordlist)
    /// </summary>
    public int tts_conto { get; set; }

    /// <summary>
    /// tipologia di fabb/disponibilità
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string tts_subtipo { get; set; } = null!;

    /// <summary>
    /// Quantità (del fabb. o dell&apos;ordine/dispon : se movord, il residuo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tts_quares { get; set; }

    /// <summary>
    /// stringa descrizione ordine/impegno
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string tts_ident { get; set; } = null!;

    /// <summary>
    /// Evaso (se movord)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tts_flevas { get; set; } = null!;

    /// <summary>
    /// Prenotato (se movord)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tts_flevapre { get; set; } = null!;

    /// <summary>
    /// rk cancellato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tts_deleted { get; set; } = null!;

    /// <summary>
    /// Descr.  taglia del codart &apos; ----------------da qui in poi rel 13
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tts_tctaglia { get; set; } = null!;

    /// <summary>
    /// Indice taglia del codart
    /// </summary>
    public short tts_tcindtagl { get; set; }
}
