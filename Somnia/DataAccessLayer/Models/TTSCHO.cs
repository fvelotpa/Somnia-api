using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("TTSCHO")]
[Index("mo_codart", "mo_magaz", Name = "TTSCHO_keysec")]
[Index("mo_progr", Name = "TTSCHO_mo_progr", IsUnique = true)]
public partial class TTSCHO
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    public int instid { get; set; }

    /// <summary>
    /// Tipo documento (S=da zzdispsca, altro da movord o ordlist O H Y X , T=task )
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    public short mo_anno { get; set; }

    /// <summary>
    /// Serie numerazione documento
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mo_serie { get; set; } = null!;

    /// <summary>
    /// Numero documento o per i task n. commessa
    /// </summary>
    public int mo_numord { get; set; }

    /// <summary>
    /// Riga
    /// </summary>
    public int mo_riga { get; set; }

    /// <summary>
    /// id. progr. di ordlist oppure, per zzdispsca, ttd_progr, oppure per task n. task
    /// </summary>
    public int mo_olprogr { get; set; }

    /// <summary>
    /// M=movord O = ordlist Z=zzdispsca T=task di Project management
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_origine { get; set; } = null!;

    /// <summary>
    /// Cod. Articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string mo_codart { get; set; } = null!;

    /// <summary>
    /// Data Consegna
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mo_datcons { get; set; }

    /// <summary>
    /// Magazzino
    /// </summary>
    public short mo_magaz { get; set; }

    /// <summary>
    /// unità di misura
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? mo_unmis { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? mo_descr { get; set; }

    /// <summary>
    /// Colli ordinati
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_colli { get; set; }

    /// <summary>
    /// Colli evasi
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_coleva { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quant { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quaeva { get; set; }

    /// <summary>
    /// Evasione C/S
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flevas { get; set; } = null!;

    /// <summary>
    /// Colli prenotati
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_colpre { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_quapre { get; set; }

    /// <summary>
    /// Prenotazione C/S
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flevapre { get; set; } = null!;

    /// <summary>
    /// Prezzo
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mo_prezzo { get; set; }

    /// <summary>
    /// Sconto 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_scont1 { get; set; }

    /// <summary>
    /// Sconto 2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_scont2 { get; set; }

    /// <summary>
    /// Sconto 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_scont3 { get; set; }

    /// <summary>
    /// Perc. Provvigioni 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_provv { get; set; }

    /// <summary>
    /// Cod. Iva
    /// </summary>
    public short mo_codiva { get; set; }

    /// <summary>
    /// Prezzo Iva compresa
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mo_preziva { get; set; }

    /// <summary>
    /// prezzo in valuta
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mo_prezvalc { get; set; }

    /// <summary>
    /// Commessa (prod.)
    /// </summary>
    public int mo_commen { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? mo_note { get; set; }

    /// <summary>
    /// Contropartita
    /// </summary>
    public short mo_controp { get; set; }

    /// <summary>
    /// Stampa (X=sc.merce ics)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_stasino { get; set; } = null!;

    /// <summary>
    /// Perc. Provvigioni 2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_provv2 { get; set; }

    /// <summary>
    /// Tipo ordine collegato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? mo_tiporkor { get; set; }

    /// <summary>
    /// Anno ordine collegato
    /// </summary>
    public short mo_annoor { get; set; }

    /// <summary>
    /// Serie numeraz. ordine collegato
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? mo_serieor { get; set; }

    /// <summary>
    /// Numero ordine collegato
    /// </summary>
    public int mo_numordor { get; set; }

    /// <summary>
    /// Riag ordine collegato
    /// </summary>
    public int? mo_rigaor { get; set; }

    /// <summary>
    /// Prezzo di listino
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mo_prelist { get; set; }

    /// <summary>
    /// Cod. linea
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string mo_codcfam { get; set; } = null!;

    /// <summary>
    /// Commessa (CA)
    /// </summary>
    public int mo_commeca { get; set; }

    /// <summary>
    /// Sottocommessa
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string mo_subcommeca { get; set; } = null!;

    /// <summary>
    /// Valore residuo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_valore { get; set; }

    /// <summary>
    /// Conto di contropartita
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_contocontr { get; set; }

    /// <summary>
    /// Cod. centro C.A.
    /// </summary>
    public int mo_codcena { get; set; }

    /// <summary>
    /// Descizione aggiuntiva
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? mo_desint { get; set; }

    /// <summary>
    /// Cod. Vuoto
    /// </summary>
    public short mo_codvuo { get; set; }

    /// <summary>
    /// Valore Provvigioni 1
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_vprovv { get; set; }

    /// <summary>
    /// Valore Provvigioni 2
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_vprovv2 { get; set; }

    /// <summary>
    /// Unità misura principale
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mo_ump { get; set; } = null!;

    /// <summary>
    /// Confermato S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_confermato { get; set; } = null!;

    /// <summary>
    /// Lotto
    /// </summary>
    public int mo_lotto { get; set; }

    /// <summary>
    /// Rilasciato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_rilasciato { get; set; } = null!;

    /// <summary>
    /// Aperto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_aperto { get; set; } = null!;

    /// <summary>
    /// Ricalcola impegni S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_ricimp { get; set; } = null!;

    /// <summary>
    /// Data consegna originaria
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mo_datconsor { get; set; }

    /// <summary>
    /// Cod. cliente versione db
    /// </summary>
    public int mo_codclie { get; set; }

    /// <summary>
    /// Misura 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_misura1 { get; set; }

    /// <summary>
    /// Misura 2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_misura2 { get; set; }

    /// <summary>
    /// Misura 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_misura3 { get; set; }

    /// <summary>
    /// Data ultimo agg. riga
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mo_ultagg { get; set; }

    /// <summary>
    /// Per qta prezzo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_perqta { get; set; }

    /// <summary>
    /// Flag kit (nessuno, anal. sintet, comp.anal, comp.sint)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_flkit { get; set; } = null!;

    /// <summary>
    /// Rif. alla riga del padre-kit
    /// </summary>
    public int mo_ktriga { get; set; }

    /// <summary>
    /// Prezzo con ivain valuta
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mo_prezivav { get; set; }

    /// <summary>
    /// Valore residuo riga in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_valorev { get; set; }

    /// <summary>
    /// Valore complessivo originario (eq. come significato a mm_valore)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_valoremm { get; set; }

    /// <summary>
    /// Sconto 4
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_scont4 { get; set; }

    /// <summary>
    /// Sconto 5
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_scont5 { get; set; }

    /// <summary>
    /// Sconto 6
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_scont6 { get; set; }

    /// <summary>
    /// data ordine
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? mo_datord { get; set; }

    /// <summary>
    /// cod. cli/forn
    /// </summary>
    public int mo_conto { get; set; }

    /// <summary>
    /// desc. cliente/forn.
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? mo_descr1 { get; set; }

    /// <summary>
    /// rif. testord
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? mo_riferim { get; set; }

    /// <summary>
    /// n. part. da testord
    /// </summary>
    public int mo_numpar { get; set; }

    /// <summary>
    /// alfa partita da testord
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mo_alfpar { get; set; } = null!;

    /// <summary>
    /// anno partita da testord
    /// </summary>
    public short mo_annpar { get; set; }

    /// <summary>
    /// Progr. id. lista di produzione (solo per S : da ttd_progrlp)
    /// </summary>
    public int mo_progrlp { get; set; }

    /// <summary>
    /// Stato riga ordlist (S=confermato per suc. elab., F=congelato, blank=generato X=temporaneo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_stato { get; set; } = null!;

    /// <summary>
    /// Agg. Impegnato
    /// </summary>
    public short mo_impeg { get; set; }

    /// <summary>
    /// Agg. Ordinato
    /// </summary>
    public short mo_ordin { get; set; }

    /// <summary>
    /// n. fase (terzista di fase)
    /// </summary>
    public short mo_fase { get; set; }

    /// <summary>
    /// cod. art padre (solo per gli  Y di ordlist e movord) dalla riga H relativa
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? mo_codpadr { get; set; }

    /// <summary>
    /// des padre (solo per gli Y di ordlist e movord)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? mo_despadr { get; set; }

    /// <summary>
    /// fase padre (solo per gli Y di ordlist e movord)
    /// </summary>
    public short? mo_fasepadr { get; set; }

    /// <summary>
    /// progressivo
    /// </summary>
    [Key]
    public int mo_progr { get; set; }

    /// <summary>
    /// è una esistenza
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_esistenza { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quant01 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quant02 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quant03 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quant04 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quant05 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quant06 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quant07 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quant08 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quant09 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quant10 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quant11 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quant12 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quant13 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quant14 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quant15 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quant16 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quant17 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quant18 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quant19 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quant20 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quant21 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quant22 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quant23 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quant24 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quaeva01 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quaeva02 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quaeva03 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quaeva04 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quaeva05 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quaeva06 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quaeva07 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quaeva08 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quaeva09 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quaeva10 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quaeva11 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quaeva12 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quaeva13 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quaeva14 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quaeva15 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quaeva16 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quaeva17 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quaeva18 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quaeva19 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quaeva20 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quaeva21 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quaeva22 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quaeva23 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal? mo_quaeva24 { get; set; }

    /// <summary>
    /// Descr.  taglia del padre (per i rk Y)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string mo_tctaglia { get; set; } = null!;

    /// <summary>
    /// Importo provv. 3.o agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_vprovv3 { get; set; }

    /// <summary>
    /// Importo provv. 4.o agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_vprovv4 { get; set; }

    /// <summary>
    /// Importo provv. 5.o agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mo_vprovv5 { get; set; }

    /// <summary>
    /// Perc. 3.a provvigione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_provv3 { get; set; }

    /// <summary>
    /// Perc. 4.a provvigione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_provv4 { get; set; }

    /// <summary>
    /// Perc. 5.a provvigione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mo_provv5 { get; set; }

    /// <summary>
    /// Commessa (CA) 2
    /// </summary>
    public int mo_commeca2 { get; set; }

    /// <summary>
    /// Sottocommessa 2
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string mo_subcommeca2 { get; set; } = null!;

    /// <summary>
    /// costo medio/ultimo/standard al momento dell&apos;ins. riga
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mo_costorel { get; set; }

    /// <summary>
    /// Data calcolo costi
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? mo_costoreldt { get; set; }
}
